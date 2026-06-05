using FeeManagerInfrastructure.Tenancy;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerWeb.Middleware
{
    public class TenantResolutionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<TenantResolutionMiddleware> _logger;

        public TenantResolutionMiddleware(RequestDelegate next, ILogger<TenantResolutionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext)
        {
            try
            {
                // Skip tenant resolution for SuperAdmin users unless they're impersonating
                if (context.User.IsInRole("SuperAdmin"))
                {
                    // Check if SuperAdmin is impersonating a tenant (stored in session)
                    try
                    {
                        var impersonatedTenantIdBytes = new byte[4];
                        if (context.Session.TryGetValue("ImpersonatedTenantId", out var tenantIdBytes) && 
                            tenantIdBytes.Length == 4)
                        {
                            var impersonatedTenantId = BitConverter.ToInt32(tenantIdBytes, 0);
                            
                            string? tenantName = null;
                            if (context.Session.TryGetValue("ImpersonatedTenantName", out var tenantNameBytes))
                            {
                                tenantName = System.Text.Encoding.UTF8.GetString(tenantNameBytes);
                            }
                            
                            string? tenantDatabase = null;
                            if (context.Session.TryGetValue("ImpersonatedTenantDatabase", out var tenantDatabaseBytes))
                            {
                                tenantDatabase = System.Text.Encoding.UTF8.GetString(tenantDatabaseBytes);
                            }
                            
                            // Check if this is an impersonation session
                            bool isImpersonating = false;
                            if (context.Session.TryGetValue("IsImpersonating", out var isImpersonatingBytes))
                            {
                                var isImpersonatingString = System.Text.Encoding.UTF8.GetString(isImpersonatingBytes);
                                isImpersonating = isImpersonatingString == "true";
                            }
                            
                            if (isImpersonating)
                            {
                                tenantContext.SetTenantImpersonation(impersonatedTenantId, tenantName ?? "Unknown", tenantDatabase);
                            }
                            else
                            {
                                tenantContext.SetTenant(impersonatedTenantId, tenantName ?? "Unknown", tenantDatabase);
                            }
                            
                            _logger.LogInformation("SuperAdmin {Action} tenant {TenantId}: {TenantName}", 
                                isImpersonating ? "impersonating" : "viewing", impersonatedTenantId, tenantName);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error reading impersonation session data");
                    }
                    // If SuperAdmin is not impersonating, leave tenant context null for full access
                }
                else
                {
                    // For regular users, resolve tenant from user claims or other methods
                    await ResolveTenantFromUser(context, tenantContext);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resolving tenant context");
            }

            await _next(context);
        }

        private async Task ResolveTenantFromUser(HttpContext context, ITenantContext tenantContext)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                // Skip tenant validation for SuperAdmin users
                if (context.User.IsInRole("SuperAdmin"))
                {
                    tenantContext.SetSuperAdminMode();
                    _logger.LogDebug("SuperAdmin user detected, bypassing tenant validation");
                    return;
                }

                // Get tenant ID from user claims (set during login)
                var tenantIdClaim = context.User.FindFirst("TenantId");
                if (tenantIdClaim != null && int.TryParse(tenantIdClaim.Value, out int tenantId))
                {
                    // Check if tenant is active
                    try
                    {
                        using var scope = context.RequestServices.CreateScope();
                        var dbContext = scope.ServiceProvider.GetRequiredService<FeeManagerInfrastructure.Data.FeeManagerDbContext>();
                        
                        var tenant = await dbContext.Tenants
                            .AsNoTracking()
                            .FirstOrDefaultAsync(t => t.Id == tenantId);

                        if (tenant == null)
                        {
                            _logger.LogWarning("User belongs to non-existent tenant {TenantId}. Signing out user.", tenantId);
                            await SignOutUser(context);
                            return;
                        }

                        if (!tenant.IsActive)
                        {
                            _logger.LogWarning("User belongs to deactivated tenant {TenantId}: {TenantName}. Access denied.", tenantId, tenant.Name);
                            await SignOutUser(context);
                            context.Response.StatusCode = 403;
                            await context.Response.WriteAsync("Access denied: Your organization has been deactivated. Please contact support.");
                            return;
                        }

                        // Tenant is active, proceed with normal tenant context
                        var tenantNameClaim = context.User.FindFirst("TenantName");
                        var tenantDatabaseClaim = context.User.FindFirst("TenantDatabase");

                        tenantContext.SetTenant(
                            tenantId, 
                            tenantNameClaim?.Value ?? tenant.Name,
                            tenantDatabaseClaim?.Value ?? tenant.DatabaseName);

                        _logger.LogDebug("Tenant context resolved from user claims: {TenantId} - {TenantName}", tenantId, tenant.Name);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error validating tenant {TenantId} during request", tenantId);
                        await SignOutUser(context);
                        context.Response.StatusCode = 500;
                        await context.Response.WriteAsync("An error occurred while validating your access. Please try again.");
                        return;
                    }
                }
            }
        }

        private async Task SignOutUser(HttpContext context)
        {
            try
            {
                using var scope = context.RequestServices.CreateScope();
                var signInManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.SignInManager<FeeManagerDomain.Identity.ApplicationUser>>();
                await signInManager.SignOutAsync();
                _logger.LogInformation("User signed out due to tenant validation failure");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error signing out user during tenant validation");
            }
        }
    }
}
