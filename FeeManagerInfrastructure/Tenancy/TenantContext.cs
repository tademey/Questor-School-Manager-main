using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace FeeManagerInfrastructure.Tenancy
{
    /// <summary>
    /// HTTP context-based implementation of tenant context management
    /// </summary>
    public class TenantContext : ITenantContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string TenantIdKey = "TenantId";
        private const string TenantNameKey = "TenantName";
        private const string TenantDatabaseKey = "TenantDatabase";
        private const string IsImpersonatingKey = "IsImpersonating";
        private const string IsSuperAdminKey = "IsSuperAdmin";

        public TenantContext(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int? CurrentTenantId 
        { 
            get
            {
                var httpContext = _httpContextAccessor.HttpContext;
                if (httpContext == null) return null;

                // SuperAdmin (non-impersonating) bypasses tenant scoping
                if (IsSuperAdmin && !IsImpersonating)
                    return null;

                // Already resolved in this request
                if (httpContext.Items.ContainsKey(TenantIdKey) && httpContext.Items[TenantIdKey] is int cachedId)
                    return cachedId;

                // Fallback: attempt to derive from user claims if authenticated
                if (httpContext.User?.Identity?.IsAuthenticated == true)
                {
                    var claim = httpContext.User.FindFirst("TenantId") ?? httpContext.User.FindFirst("tenant_id");
                    if (claim != null && int.TryParse(claim.Value, out var derivedIdFromClaim))
                    {
                        httpContext.Items[TenantIdKey] = derivedIdFromClaim;
                        return derivedIdFromClaim;
                    }
                }

                return null;
            }
        }

        public string? CurrentTenantName 
        { 
            get
            {
                var httpContext = _httpContextAccessor.HttpContext;
                return httpContext?.Items[TenantNameKey] as string;
            }
        }

        public string? CurrentTenantDatabaseName 
        { 
            get
            {
                var httpContext = _httpContextAccessor.HttpContext;
                return httpContext?.Items[TenantDatabaseKey] as string;
            }
        }

        public bool HasTenant => CurrentTenantId.HasValue;

        public bool IsImpersonating
        {
            get
            {
                var httpContext = _httpContextAccessor.HttpContext;
                if (httpContext?.Items.ContainsKey(IsImpersonatingKey) == true)
                {
                    return httpContext.Items[IsImpersonatingKey] is true;
                }
                return false;
            }
        }

        public bool IsSuperAdmin
        {
            get
            {
                var httpContext = _httpContextAccessor.HttpContext;
                if (httpContext?.Items.ContainsKey(IsSuperAdminKey) == true)
                {
                    return httpContext.Items[IsSuperAdminKey] is true;
                }
                return false;
            }
        }

        public void SetTenant(int tenantId, string tenantName, string? databaseName = null)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                httpContext.Items[TenantIdKey] = tenantId;
                httpContext.Items[TenantNameKey] = tenantName;
                
                if (!string.IsNullOrWhiteSpace(databaseName))
                {
                    httpContext.Items[TenantDatabaseKey] = databaseName;
                }

                // Store in session for persistence across requests (for impersonation)
                try
                {
                    httpContext.Session.Set("ImpersonatedTenantId", BitConverter.GetBytes(tenantId));
                    httpContext.Session.Set("ImpersonatedTenantName", System.Text.Encoding.UTF8.GetBytes(tenantName));
                    if (!string.IsNullOrWhiteSpace(databaseName))
                    {
                        httpContext.Session.Set("ImpersonatedTenantDatabase", System.Text.Encoding.UTF8.GetBytes(databaseName));
                    }
                }
                catch
                {
                    // Session might not be available, ignore
                }
            }
        }

        public void SetTenantImpersonation(int tenantId, string tenantName, string? databaseName = null)
        {
            SetTenant(tenantId, tenantName, databaseName);
            
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                httpContext.Items[IsImpersonatingKey] = true;
                try
                {
                    httpContext.Session.Set("IsImpersonating", System.Text.Encoding.UTF8.GetBytes("true"));
                }
                catch
                {
                    // Session might not be available, ignore
                }
            }
        }

        public void ClearTenant()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                httpContext.Items.Remove(TenantIdKey);
                httpContext.Items.Remove(TenantNameKey);
                httpContext.Items.Remove(TenantDatabaseKey);
                httpContext.Items.Remove(IsImpersonatingKey);
                httpContext.Items.Remove(IsSuperAdminKey);

                // Clear session data
                try
                {
                    httpContext.Session.Remove("ImpersonatedTenantId");
                    httpContext.Session.Remove("ImpersonatedTenantName");
                    httpContext.Session.Remove("ImpersonatedTenantDatabase");
                    httpContext.Session.Remove("IsImpersonating");
                }
                catch
                {
                    // Session might not be available, ignore
                }
            }
        }

        public void SetSuperAdminMode()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                httpContext.Items[IsSuperAdminKey] = true;
                
                // Clear any tenant context since SuperAdmin has cross-tenant access
                httpContext.Items.Remove(TenantIdKey);
                httpContext.Items.Remove(TenantNameKey);
                httpContext.Items.Remove(TenantDatabaseKey);
            }
        }
    }
}
