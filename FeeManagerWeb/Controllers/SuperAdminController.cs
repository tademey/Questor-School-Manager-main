using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FeeManagerInfrastructure.Data;
using FeeManagerInfrastructure.Tenancy;
using FeeManagerDomain.Tenancy;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using FeeManagerWeb.Models;
using Microsoft.AspNetCore.Identity;
using FeeManagerDomain.Identity;

namespace FeeManagerWeb.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class SuperAdminController : Controller
    {
        private readonly FeeManagerDbContext _context;
        private readonly ITenantContext _tenantContext;
        private readonly ILogger<SuperAdminController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;

        public SuperAdminController(
            FeeManagerDbContext context,
            ITenantContext tenantContext,
            ILogger<SuperAdminController> logger,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _tenantContext = tenantContext;
            _logger = logger;
            _userManager = userManager;
        }

        // GET: SuperAdmin Dashboard
        public async Task<IActionResult> Index()
        {
            await LogSuperAdminAction("Dashboard Access", new { });

            var viewModel = new SuperAdminDashboardViewModel
            {
                TotalTenants = await _context.Tenants.CountAsync(),
                ActiveTenants = await _context.Tenants.CountAsync(t => t.IsActive),
                TotalUsers = await _context.Users.IgnoreQueryFilters().CountAsync(),
                ActiveUsers = await _context.Users.IgnoreQueryFilters().CountAsync(u => u.IsActive),
                RecentTenants = await _context.Tenants
                    .OrderByDescending(t => t.CreatedDate)
                    .Take(10)
                    .ToListAsync(),
                SystemHealth = await GetSystemHealthStatusDetails()
            };

            return View(viewModel);
        }

        // GET: Tenant Management
        public async Task<IActionResult> Tenants()
        {
            await LogSuperAdminAction("Tenant List Access", new { });

            var tenants = await _context.Tenants
                .Select(t => new TenantManagementViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    ContactEmail = t.ContactEmail,
                    IsActive = t.IsActive,
                    CreatedDate = t.CreatedDate,
                    UserCount = _context.Users.IgnoreQueryFilters().Count(u => u.TenantId == t.Id),
                    SubscriptionType = t.SubscriptionType,
                    DatabaseName = t.DatabaseName,
                    TimeZone = "UTC", // Default value for now
                    Currency = "USD" // Default value for now
                })
                .OrderByDescending(t => t.CreatedDate)
                .ToListAsync();

            return View(tenants);
        }

        // GET: Create Tenant
        public IActionResult CreateTenant()
        {
            return View(new CreateTenantViewModel());
        }

        // POST: Create Tenant
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTenant(CreateTenantViewModel model)
        {
            if (ModelState.IsValid)
            {
                using var tx = await _context.Database.BeginTransactionAsync();
                try
                {
                    var databaseName = GenerateValidDatabaseName(model.Name);

                    var tenant = Tenant.Create(
                        model.Name,
                        databaseName,
                        model.ContactEmail);

                    tenant.UpdateSettings("Africa/Accra", "GHS");

                    // Update school information if provided
                    tenant.UpdateSchoolInformation(
                        model.Name,
                        model.Address,
                        null,
                        null,
                        model.PostalCode,
                        "Ghana",
                        null,
                        null,
                        model.ContactEmail,
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        null
                    );

                    _context.Tenants.Add(tenant);
                    await _context.SaveChangesAsync();

                    // Create initial tenant admin user
                    var adminUser = new FeeManagerDomain.Identity.ApplicationUser
                    {
                        UserName = model.AdminEmail,
                        Email = model.AdminEmail,
                        EmailConfirmed = true,
                        FirstName = model.AdminFirstName,
                        LastName = model.AdminLastName,
                        EmployeeNumber = model.AdminEmployeeNumber,
                        TenantId = tenant.Id,
                        IsActive = true,
                        CreatedDate = DateTime.UtcNow
                    };

                    var createResult = await _userManager.CreateAsync(adminUser, model.AdminPassword);
                    if (!createResult.Succeeded)
                    {
                        foreach (var err in createResult.Errors)
                        {
                            ModelState.AddModelError(string.Empty, err.Description);
                        }
                        await tx.RollbackAsync();
                        return View(model);
                    }

                    var roleResult = await _userManager.AddToRoleAsync(adminUser, "TenantAdmin");
                    if (!roleResult.Succeeded)
                    {
                        foreach (var err in roleResult.Errors)
                        {
                            ModelState.AddModelError(string.Empty, err.Description);
                        }
                        await tx.RollbackAsync();
                        return View(model);
                    }

                    await tx.CommitAsync();

                    await LogSuperAdminAction("Tenant + Admin Created", new { TenantId = tenant.Id, TenantName = tenant.Name, AdminEmail = adminUser.Email });
                    TempData["SuccessMessage"] = $"Tenant '{tenant.Name}' and admin '{adminUser.Email}' created successfully.";
                    return RedirectToAction(nameof(Tenants));
                }
                catch (Exception ex)
                {
                    await tx.RollbackAsync();
                    _logger.LogError(ex, "Error creating tenant and admin");
                    ModelState.AddModelError(string.Empty, "Unexpected error creating tenant. Please try again.");
                }
            }

            return View(model);
        }

        // POST: Impersonate Tenant
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImpersonateTenant(int tenantId)
        {
            var tenant = await _context.Tenants.FindAsync(tenantId);
            if (tenant == null)
            {
                TempData["ErrorMessage"] = "Tenant not found.";
                return RedirectToAction(nameof(Tenants));
            }

            // Set tenant context for impersonation
            _tenantContext.SetTenantImpersonation(tenant.Id, tenant.Name, tenant.DatabaseName);

            await LogSuperAdminAction("Tenant Impersonation", new { TenantId = tenantId, TenantName = tenant.Name });

            TempData["InfoMessage"] = $"Now viewing as tenant: {tenant.Name}";
            return RedirectToAction("Index", "Home");
        }

        // POST: Stop Impersonation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StopImpersonation()
        {
            var currentTenantId = _tenantContext.CurrentTenantId;
            _tenantContext.ClearTenant();

            await LogSuperAdminAction("Stop Tenant Impersonation", new { PreviousTenantId = currentTenantId });

            TempData["InfoMessage"] = "Returned to SuperAdmin view.";
            return RedirectToAction(nameof(Index));
        }

        // GET: System Health
        public async Task<IActionResult> SystemHealth()
        {
            await LogSuperAdminAction("System Health Check", new { });

            var healthStatus = await GetSystemHealthStatus();
            return View(healthStatus);
        }

        // GET: Audit Logs
        public async Task<IActionResult> AuditLogs(int page = 1, int pageSize = 50)
        {
            await LogSuperAdminAction("Audit Log Access", new { Page = page, PageSize = pageSize });

            // This would typically come from a dedicated audit log table
            // For now, we'll show a placeholder
            var viewModel = new AuditLogViewModel
            {
                CurrentPage = page,
                PageSize = pageSize,
                TotalLogs = 0,
                Logs = new List<AuditLogEntry>()
            };

            return View(viewModel);
        }

        // GET: System Logs
        public async Task<IActionResult> SystemLogs(int page = 1, int pageSize = 50)
        {
            await LogSuperAdminAction("System Logs Access", new { Page = page, PageSize = pageSize });
            
            // This would typically come from a dedicated logging system
            // For now, we'll show a placeholder
            var viewModel = new AuditLogViewModel
            {
                CurrentPage = page,
                PageSize = pageSize,
                TotalLogs = 0,
                Logs = new List<AuditLogEntry>()
            };

            return View(viewModel);
        }

        // GET: System Settings
        public async Task<IActionResult> SystemSettings()
        {
            await LogSuperAdminAction("System Settings Access", new { });
            
            // This would show system-wide configuration options
            return View();
        }

        // GET: Edit Tenant
        public async Task<IActionResult> EditTenant(int id)
        {
            var tenant = await _context.Tenants.FindAsync(id);
            if (tenant == null)
            {
                return NotFound();
            }

            var viewModel = new CreateTenantViewModel
            {
                Name = tenant.Name,
                ContactEmail = tenant.ContactEmail,
                DatabaseName = tenant.DatabaseName,
                SubscriptionType = tenant.SubscriptionType,
                TimeZone = tenant.TimeZone ?? "UTC",
                Currency = tenant.Currency ?? "USD"
            };

            await LogSuperAdminAction("Edit Tenant Access", new { TenantId = id, TenantName = tenant.Name });
            return View(viewModel);
        }

        // POST: Edit Tenant
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTenant(int id, CreateTenantViewModel model)
        {
            var tenant = await _context.Tenants.FindAsync(id);
            if (tenant == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                tenant.UpdateDetails(model.Name, model.ContactEmail);
                tenant.UpdateSettings("Africa/Accra", "GHS");

                await _context.SaveChangesAsync();
                await LogSuperAdminAction("Tenant Updated", new { TenantId = id, TenantName = tenant.Name });

                TempData["SuccessMessage"] = $"Tenant '{tenant.Name}' updated successfully.";
                return RedirectToAction(nameof(Tenants));
            }

            return View(model);
        }

        // POST: Activate Tenant
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActivateTenant(int id)
        {
            var tenant = await _context.Tenants.FindAsync(id);
            if (tenant == null)
            {
                return NotFound();
            }

            tenant.Activate();
            await _context.SaveChangesAsync();
            await LogSuperAdminAction("Tenant Activated", new { TenantId = id, TenantName = tenant.Name });

            TempData["SuccessMessage"] = $"Tenant '{tenant.Name}' activated successfully.";
            return RedirectToAction(nameof(Tenants));
        }

        // POST: Deactivate Tenant
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeactivateTenant(int id)
        {
            var tenant = await _context.Tenants.FindAsync(id);
            if (tenant == null)
            {
                return NotFound();
            }

            tenant.Deactivate();
            await _context.SaveChangesAsync();
            await LogSuperAdminAction("Tenant Deactivated", new { TenantId = id, TenantName = tenant.Name });

            TempData["SuccessMessage"] = $"Tenant '{tenant.Name}' deactivated successfully.";
            return RedirectToAction(nameof(Tenants));
        }

        // GET: View Tenant Details
        [HttpGet]
        public async Task<IActionResult> ViewTenant(int id)
        {
            var tenant = await _context.Tenants
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tenant == null)
            {
                return NotFound();
            }

            var userCount = await _context.Users.IgnoreQueryFilters().CountAsync(u => u.TenantId == tenant.Id);
            var activeUserCount = await _context.Users.IgnoreQueryFilters().CountAsync(u => u.TenantId == tenant.Id && u.IsActive);

            var vm = new TenantDetailsViewModel
            {
                Id = tenant.Id,
                Name = tenant.Name,
                ContactEmail = tenant.ContactEmail,
                DatabaseName = tenant.DatabaseName,
                SubscriptionType = tenant.SubscriptionType,
                CreatedDate = tenant.CreatedDate,
                IsActive = tenant.IsActive,
                TimeZone = tenant.TimeZone ?? "UTC",
                Currency = tenant.Currency ?? "USD",
                TotalUsers = userCount,
                ActiveUsers = activeUserCount,
                InactiveUsers = userCount - activeUserCount
            };

            await LogSuperAdminAction("View Tenant Details", new { TenantId = tenant.Id, TenantName = tenant.Name });
            return View(vm);
        }

        // Helper method for getting system health percentage
        private async Task<int> GetSystemHealthStatus()
        {
            try
            {
                var healthCheck = await GetSystemHealthStatusDetails();
                // Simple health calculation based on database connection
                return healthCheck.DatabaseConnection == "Healthy" ? 95 : 25;
            }
            catch
            {
                return 0;
            }
        }

        private async Task<SystemHealthViewModel> GetSystemHealthStatusDetails()
        {
            try
            {
                var dbConnectionHealthy = await _context.Database.CanConnectAsync();
                var tenantCount = await _context.Tenants.CountAsync();
                var userCount = await _context.Users.IgnoreQueryFilters().CountAsync();

                    return new SystemHealthViewModel
                    {
                        DatabaseConnection = dbConnectionHealthy ? "Healthy" : "Unhealthy",
                        RedisConnection = "Unknown",
                        EmailService = "Unknown",
                        FileStorage = "Unknown",
                        OverallHealthPercentage = dbConnectionHealthy ? 95 : 10,
                        LastCheck = DateTime.UtcNow
                    };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking system health");
                    return new SystemHealthViewModel
                    {
                        DatabaseConnection = "Error",
                        RedisConnection = "Unknown",
                        EmailService = "Unknown",
                        FileStorage = "Unknown",
                        OverallHealthPercentage = 0,
                        LastCheck = DateTime.UtcNow
                    };
            }
        }

        // GET: Manage Tenant Users
        public async Task<IActionResult> ManageTenantUsers(int id)
        {
            var tenant = await _context.Tenants.FindAsync(id);
            if (tenant == null)
            {
                return NotFound();
            }

            // Get all users for this tenant, ignoring query filters
            var users = await _context.Users
                .IgnoreQueryFilters()
                .Where(u => u.TenantId == id)
                .Select(u => new TenantUserViewModel
                {
                    Id = u.Id,
                    FirstName = u.FirstName ?? string.Empty,
                    LastName = u.LastName ?? string.Empty,
                    Email = u.Email ?? string.Empty,
                    UserName = u.UserName ?? string.Empty,
                    IsActive = u.IsActive,
                    LastLoginDate = u.LastLoginDate,
                    CreatedDate = u.CreatedDate,
                    // We'll get roles separately
                    Roles = new List<string>()
                })
                .ToListAsync();

            // Get roles for each user
            foreach (var user in users)
            {
                var userRoles = await _context.UserRoles
                    .IgnoreQueryFilters()
                    .Where(ur => ur.UserId == user.Id)
                    .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name)
                    .ToListAsync();
                // Normalize to non-null, non-empty strings to satisfy List<string>
                user.Roles = (userRoles ?? new List<string?>())
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .Select(n => n!)
                    .ToList();
            }

            var viewModel = new ManageTenantUsersViewModel
            {
                TenantId = tenant.Id,
                TenantName = tenant.Name,
                Users = users
            };

            await LogSuperAdminAction("View Tenant Users", new { TenantId = id, TenantName = tenant.Name });

            return View(viewModel);
        }

        // POST: Reset Tenant Admin Password
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetTenantAdminPassword(int userId, int tenantId)
        {
            try
            {
                var user = await _context.Users
                    .IgnoreQueryFilters()
                    .Where(u => u.Id == userId && u.TenantId == tenantId)
                    .FirstOrDefaultAsync();

                if (user == null)
                {
                    return Json(new { success = false, message = "User not found." });
                }

                // Check if user is a tenant admin
                var isAdmin = await _context.UserRoles
                    .IgnoreQueryFilters()
                    .Where(ur => ur.UserId == userId)
                    .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name)
                    .AnyAsync(roleName => roleName == "TenantAdmin" || roleName == "Manager");

                if (!isAdmin)
                {
                    return Json(new { success = false, message = "User is not a tenant administrator." });
                }

                // Generate a temporary password
                var tempPassword = GenerateTemporaryPassword();
                
                // Update user password hash directly (we'll use a simplified approach)
                var passwordHasher = new Microsoft.AspNetCore.Identity.PasswordHasher<FeeManagerDomain.Identity.ApplicationUser>();
                var hashedPassword = passwordHasher.HashPassword(user, tempPassword);
                
                // Update user directly in database with query filters ignored
                await _context.Database.ExecuteSqlRawAsync(
                    "UPDATE Users SET PasswordHash = {0}, SecurityStamp = {1} WHERE Id = {2}",
                    hashedPassword, Guid.NewGuid().ToString(), userId);

                await LogSuperAdminAction("Reset Tenant Admin Password", new 
                { 
                    UserId = userId, 
                    UserEmail = user.Email, 
                    TenantId = tenantId,
                    TempPassword = tempPassword // This is logged for SuperAdmin to share with user
                });

                return Json(new 
                { 
                    success = true, 
                    message = "Password reset successfully.", 
                    tempPassword = tempPassword,
                    userEmail = user.Email
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting tenant admin password for UserId: {UserId}", userId);
                return Json(new { success = false, message = "An error occurred while resetting the password." });
            }
        }

        private string GenerateTemporaryPassword()
        {
            // Generate a secure temporary password
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 12)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private Task LogSuperAdminAction(string action, object data)
        {
            try
            {
                _logger.LogWarning("🔐 SUPERADMIN AUDIT: Action={Action}, Data={Data}, User={User}, IP={IP}, Time={Time}",
                    action,
                    System.Text.Json.JsonSerializer.Serialize(data),
                    User?.Identity?.Name ?? "Unknown",
                    HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown",
                    DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to log SuperAdmin action: {Action}", action);
            }
            return Task.CompletedTask;
        }

        private string GenerateValidDatabaseName(string tenantName)
        {
            // Remove invalid characters and keep only letters, numbers, and replace spaces/other chars with underscores
            var cleanName = System.Text.RegularExpressions.Regex.Replace(tenantName, @"[^a-zA-Z0-9]", "_");
            
            // Remove multiple consecutive underscores
            cleanName = System.Text.RegularExpressions.Regex.Replace(cleanName, @"_+", "_");
            
            // Remove leading/trailing underscores
            cleanName = cleanName.Trim('_');
            
            // Ensure it starts with a letter (good practice for database names)
            if (!System.Text.RegularExpressions.Regex.IsMatch(cleanName, @"^[a-zA-Z]"))
            {
                cleanName = "DB_" + cleanName;
            }
            
            // Prefix with FeeManager and ensure it's not too long
            var databaseName = $"FeeManager_{cleanName}";
            
            // Truncate if too long (PostgreSQL limit is 63 characters for identifiers)
            if (databaseName.Length > 50) // Leave some room for safety
            {
                databaseName = databaseName.Substring(0, 50).TrimEnd('_');
            }
            
            return databaseName;
        }
    }
}
