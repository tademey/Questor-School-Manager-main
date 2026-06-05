using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FeeManagerDomain.Identity;
using FeeManagerInfrastructure.Data;
using System.Transactions;

namespace FeeManagerWeb.Services
{
    public class RoleSeeder
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly FeeManagerDbContext _dbContext;
        private readonly ILogger<RoleSeeder> _logger;

        public RoleSeeder(
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager,
            FeeManagerDbContext dbContext,
            ILogger<RoleSeeder> logger)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task SeedRolesAsync()
        {
            var roles = new[]
            {
                new { Name = "SuperAdmin", Description = "System super administrator - can manage tenants" },
                new { Name = "TenantAdmin", Description = "Tenant administrator - can manage users within their tenant" },
                new { Name = "Manager", Description = "Management level access to financial and student data" },
                new { Name = "Accountant", Description = "Financial management and payment processing" },
                new { Name = "Clerk", Description = "Basic data entry and viewing permissions" },
                new { Name = "User", Description = "Basic user access" }
            };

            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role.Name))
                {
                    var applicationRole = new ApplicationRole
                    {
                        Name = role.Name,
                        NormalizedName = role.Name.ToUpper(),
                        Description = role.Description,
                        IsActive = true,
                        CreatedDate = DateTime.UtcNow
                    };

                    var result = await _roleManager.CreateAsync(applicationRole);
                    if (result.Succeeded)
                    {
                        _logger.LogInformation($"✅ Role '{role.Name}' created successfully.");
                    }
                    else
                    {
                        _logger.LogError($"❌ Failed to create role '{role.Name}': {string.Join(", ", result.Errors.Select(e => e.Description))}");
                    }
                }
                else
                {
                    _logger.LogInformation($"ℹ️ Role '{role.Name}' already exists.");
                }
            }
        }

        public async Task SeedSuperAdminUserAsync()
        {
            const string adminEmail = "superadmin@feemanager.com";
            const string adminPassword = "SuperAdmin@123456";

            try
            {
                _logger.LogInformation("🔍 Checking for existing SuperAdmin user...");

                // First, ensure we can bypass query filters by using a separate context
                ApplicationUser? existingUser = null;
                using (var scope = new TransactionScope(TransactionScopeOption.Suppress, TransactionScopeAsyncFlowOption.Enabled))
                {
                    existingUser = await _dbContext.Users
                        .IgnoreQueryFilters()
                        .FirstOrDefaultAsync(u => u.Email == adminEmail);
                    scope.Complete();
                }

                if (existingUser == null)
                {
                    _logger.LogInformation("👤 Creating new SuperAdmin user...");

                    var superAdminUser = new ApplicationUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        NormalizedEmail = adminEmail.ToUpper(),
                        NormalizedUserName = adminEmail.ToUpper(),
                        EmailConfirmed = true,
                        FirstName = "Super",
                        LastName = "Administrator",
                        EmployeeNumber = "SUPER001",
                        IsActive = true,
                        CreatedDate = DateTime.UtcNow,
                        TenantId = 1, // SuperAdmin belongs to default tenant but has cross-tenant access via role
                        SecurityStamp = Guid.NewGuid().ToString()
                    };

                    // Temporarily disable query filters for user creation
                    using var transaction = await _dbContext.Database.BeginTransactionAsync();
                    try
                    {
                        var createResult = await _userManager.CreateAsync(superAdminUser, adminPassword);
                        if (createResult.Succeeded)
                        {
                            _logger.LogInformation("✅ SuperAdmin user created successfully!");

                            // Add to SuperAdmin role
                            var roleResult = await _userManager.AddToRoleAsync(superAdminUser, "SuperAdmin");
                            if (roleResult.Succeeded)
                            {
                                await transaction.CommitAsync();
                                _logger.LogInformation("✅ SuperAdmin role assigned successfully!");
                                _logger.LogWarning("🔑 SUPERADMIN LOGIN CREDENTIALS:");
                                _logger.LogWarning($"📧 Email: {adminEmail}");
                                _logger.LogWarning($"🔒 Password: {adminPassword}");
                                _logger.LogWarning("🌐 Login URL: /Account/Login");
                            }
                            else
                            {
                                await transaction.RollbackAsync();
                                _logger.LogError($"❌ Failed to assign SuperAdmin role: {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
                            }
                        }
                        else
                        {
                            await transaction.RollbackAsync();
                            _logger.LogError($"❌ Failed to create SuperAdmin user: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
                        }
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }
                else
                {
                    _logger.LogInformation("ℹ️ SuperAdmin user already exists");

                    // Ensure user is in SuperAdmin role
                    if (existingUser != null && !await _userManager.IsInRoleAsync(existingUser, "SuperAdmin"))
                    {
                        var roleResult = await _userManager.AddToRoleAsync(existingUser, "SuperAdmin");
                        if (roleResult.Succeeded)
                        {
                            _logger.LogInformation("✅ Added existing user to SuperAdmin role");
                        }
                        else
                        {
                            _logger.LogError($"❌ Failed to add SuperAdmin role: {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
                        }
                    }

                    _logger.LogWarning("🔑 EXISTING SUPERADMIN LOGIN CREDENTIALS:");
                    _logger.LogWarning($"📧 Email: {adminEmail}");
                    _logger.LogWarning($"🔒 Password: {adminPassword}");
                    _logger.LogWarning("🌐 Login URL: /Account/Login");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error during SuperAdmin user seeding");
                throw;
            }
        }
    }
}
