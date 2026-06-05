using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using FeeManagerDomain.Identity;
using FeeManagerWeb.Models.Account;
using FeeManagerInfrastructure.Tenancy;
using FeeManagerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using System.Linq;

namespace FeeManagerWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly ILogger<AccountController> _logger;
        private readonly ITenantContext _tenantContext;
        private readonly FeeManagerDbContext _dbContext;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<ApplicationRole> roleManager,
            ILogger<AccountController> logger,
            ITenantContext tenantContext,
            FeeManagerDbContext dbContext)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _logger = logger;
            _tenantContext = tenantContext;
            _dbContext = dbContext;
        }

        // GET: Account/Login
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                _logger.LogInformation("Login attempt for email: {Email}", model.Email);
                
                // Try multiple approaches to find the user
                ApplicationUser? user = null;
                
                // First, try using UserManager directly
                try
                {
                    user = await _userManager.FindByEmailAsync(model.Email);
                    _logger.LogInformation("UserManager.FindByEmailAsync result: {UserFound}", user != null ? "Found" : "Not Found");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error using UserManager.FindByEmailAsync for {Email}", model.Email);
                }
                
                // If UserManager didn't work, try direct DbContext with IgnoreQueryFilters
                if (user == null)
                {
                    try
                    {
                        _logger.LogInformation("Attempting direct database query with IgnoreQueryFilters for {Email}", model.Email);
                        user = await _dbContext.Users
                            .IgnoreQueryFilters()
                            .FirstOrDefaultAsync(u => u.Email == model.Email);
                        _logger.LogInformation("Direct database query result: {UserFound}", user != null ? "Found" : "Not Found");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error using direct database query for {Email}", model.Email);
                    }
                }
                
                // If still not found after both lookup strategies, log a minimal warning.
                if (user == null)
                {
                    _logger.LogWarning("Login user lookup failed for {Email} after UserManager and direct query attempts", model.Email);
                }

                if (user != null && user.IsActive)
                {
                    _logger.LogInformation("User found and is active, attempting password sign in for {Email}", model.Email);
                    
                    // For users found via direct database query (like SuperAdmin), we need to handle password validation manually
                    // because SignInManager.PasswordSignInAsync uses UserManager which applies query filters
                    bool passwordValid = false;
                    
                    try
                    {
                        passwordValid = await _userManager.CheckPasswordAsync(user, model.Password);
                        _logger.LogInformation("Password validation result for {Email}: {IsValid}", model.Email, passwordValid);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error validating password for {Email}", model.Email);
                    }
                    
                    if (passwordValid)
                    {
                        // Manually sign in the user with appropriate claims
                        if (await _userManager.IsInRoleAsync(user, "SuperAdmin"))
                        {
                            // Clear any existing tenant context and session data first
                            _tenantContext.ClearTenant();
                            HttpContext.Session.Remove("ImpersonatedTenantId");
                            HttpContext.Session.Remove("ImpersonatedTenantName");
                            HttpContext.Session.Remove("ImpersonatedTenantDatabase");
                            
                            // For SuperAdmin, create a clean principal without any tenant claims
                            var principal = await _signInManager.CreateUserPrincipalAsync(user);
                            
                            // Remove any tenant-related claims that might have been inherited
                            var identity = principal.Identities.First();
                            var tenantClaims = identity.Claims.Where(c => 
                                c.Type == "TenantId" || 
                                c.Type == "TenantName" || 
                                c.Type == "TenantDatabase").ToList();
                            
                            foreach (var claim in tenantClaims)
                            {
                                identity.RemoveClaim(claim);
                            }
                            
                            // Sign in with the clean principal
                            await HttpContext.SignInAsync(IdentityConstants.ApplicationScheme, principal);
                            _tenantContext.SetSuperAdminMode();
                            _logger.LogInformation("SuperAdmin {Email} logged in with clean principal (no tenant claims)", model.Email);
                        }
                        else
                        {
                            // For regular users, sign in with tenant claims
                            var principalWithClaims = await AddTenantClaimsAsync(user);
                            await HttpContext.SignInAsync(IdentityConstants.ApplicationScheme, principalWithClaims);
                            _logger.LogInformation("User {Email} logged in successfully via manual sign-in.", model.Email);
                        }
                        
                        // Update last login date
                        user.LastLoginDate = DateTime.UtcNow;
                        await _userManager.UpdateAsync(user);
                        
                        return RedirectToLocal(returnUrl);
                    }
                    else
                    {
                        _logger.LogWarning("Invalid password attempt for user {Email}.", model.Email);
                        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                        return View(model);
                    }
                }
                else
                {
                    if (user == null)
                    {
                        _logger.LogWarning("User with email {Email} not found.", model.Email);
                    }
                    else if (!user.IsActive)
                    {
                        _logger.LogWarning("User with email {Email} is deactivated.", model.Email);
                    }
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return View(model);
                }
            }

            return View(model);
        }

        // GET: Account/Register
        [Authorize(Roles = "SuperAdmin,TenantAdmin")]
        public IActionResult Register(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [Authorize(Roles = "SuperAdmin,TenantAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                // Prevent registration if tenant cannot be determined
                if (!_tenantContext.CurrentTenantId.HasValue)
                {
                    _logger.LogWarning("Registration blocked: no tenant context available for user {Email}", model.Email);
                    ModelState.AddModelError(string.Empty, "Tenant context unavailable. Cannot register user.");
                    return View(model);
                }

                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    EmployeeNumber = model.EmployeeNumber,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                    TenantId = _tenantContext.CurrentTenantId
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password.");

                    // Add user to default role (User)
                    if (await _roleManager.RoleExistsAsync("User"))
                    {
                        await _userManager.AddToRoleAsync(user, "User");
                    }

                    // Sign in with tenant claims
                    var principalWithClaims = await AddTenantClaimsAsync(user);
                    await HttpContext.SignInAsync(IdentityConstants.ApplicationScheme, principalWithClaims);
                    
                    _logger.LogInformation("User created a new account with password.");
                    return RedirectToLocal(returnUrl);
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        // POST: Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // Clear any tenant impersonation session data
            HttpContext.Session.Remove("ImpersonatedTenantId");
            HttpContext.Session.Remove("ImpersonatedTenantName");
            HttpContext.Session.Remove("ImpersonatedTenantDatabase");
            
            // Clear tenant context
            _tenantContext.ClearTenant();
            
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out and tenant context cleared.");
            return RedirectToAction("Index", "Home");
        }

        // GET: Account/Lockout
        [AllowAnonymous]
        public IActionResult Lockout()
        {
            return View();
        }

        // GET: Account/AccessDenied
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // GET: Account/Profile
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return NotFound();
            }

            if (!int.TryParse(userId, out var userIdInt))
            {
                _logger.LogError("Unable to parse user ID {UserId} to integer", userId);
                return NotFound();
            }

            var user = await _dbContext.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Id == userIdInt);
            
            if (user == null)
            {
                return NotFound();
            }

            var model = new ProfileViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                EmployeeNumber = user.EmployeeNumber,
                PhoneNumber = user.PhoneNumber,
                CreatedDate = user.CreatedDate,
                LastLoginDate = user.LastLoginDate,
                IsActive = user.IsActive
            };

            return View(model);
        }

        // GET: Account/EditProfile
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> EditProfile()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return NotFound();
            }

            if (!int.TryParse(userId, out var userIdInt))
            {
                _logger.LogError("Unable to parse user ID {UserId} to integer", userId);
                return NotFound();
            }

            var user = await _dbContext.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Id == userIdInt);
            
            if (user == null)
            {
                return NotFound();
            }

            var model = new EditProfileViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                EmployeeNumber = user.EmployeeNumber,
                PhoneNumber = user.PhoneNumber
            };

            return View(model);
        }

        // POST: Account/EditProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> EditProfile(EditProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return NotFound();
            }

            if (!int.TryParse(userId, out var userIdInt))
            {
                _logger.LogError("Unable to parse user ID {UserId} to integer", userId);
                return NotFound();
            }

            var user = await _dbContext.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Id == userIdInt);
            
            if (user == null)
            {
                return NotFound();
            }

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.EmployeeNumber = model.EmployeeNumber;
            user.PhoneNumber = model.PhoneNumber;

            // Check if email is being changed
            if (user.Email != model.Email)
            {
                var setEmailResult = await _userManager.SetEmailAsync(user, model.Email);
                if (!setEmailResult.Succeeded)
                {
                    foreach (var error in setEmailResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return View(model);
                }

                var setUsernameResult = await _userManager.SetUserNameAsync(user, model.Email);
                if (!setUsernameResult.Succeeded)
                {
                    foreach (var error in setUsernameResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return View(model);
                }
            }

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                _logger.LogInformation("User profile updated successfully");
                TempData["SuccessMessage"] = "Your profile has been updated successfully.";
                return RedirectToAction(nameof(Profile));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // GET: Account/ChangePassword
        [HttpGet]
        [Authorize]
        public IActionResult ChangePassword()
        {
            return View();
        }

        // POST: Account/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return NotFound();
            }

            if (!int.TryParse(userId, out var userIdInt))
            {
                _logger.LogError("Unable to parse user ID {UserId} to integer", userId);
                return NotFound();
            }

            var user = await _dbContext.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Id == userIdInt);
            
            if (user == null)
            {
                return NotFound();
            }

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (result.Succeeded)
            {
                // Re-sign in, preserving the current context (SuperAdmin or tenant)
                if (await _userManager.IsInRoleAsync(user, "SuperAdmin"))
                {
                    // For SuperAdmin, ensure clean context (no tenant claims)
                    _tenantContext.ClearTenant();
                    HttpContext.Session.Remove("ImpersonatedTenantId");
                    HttpContext.Session.Remove("ImpersonatedTenantName");
                    HttpContext.Session.Remove("ImpersonatedTenantDatabase");
                    
                    // Create a clean principal without tenant claims
                    var principal = await _signInManager.CreateUserPrincipalAsync(user);
                    var identity = principal.Identities.First();
                    var tenantClaims = identity.Claims.Where(c => 
                        c.Type == "TenantId" || 
                        c.Type == "TenantName" || 
                        c.Type == "TenantDatabase").ToList();
                    
                    foreach (var claim in tenantClaims)
                    {
                        identity.RemoveClaim(claim);
                    }
                    
                    await HttpContext.SignInAsync(IdentityConstants.ApplicationScheme, principal);
                    _tenantContext.SetSuperAdminMode();
                    _logger.LogInformation("SuperAdmin changed password successfully (clean principal maintained)");
                }
                else
                {
                    // For regular users, re-sign in with tenant claims preserved
                    var principalWithClaims = await AddTenantClaimsAsync(user);
                    await HttpContext.SignInAsync(IdentityConstants.ApplicationScheme, principalWithClaims);
                    _logger.LogInformation("User changed password successfully");
                }
                
                TempData["SuccessMessage"] = "Your password has been changed successfully.";
                return RedirectToAction(nameof(Profile));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // GET: Account/Settings
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Settings()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return NotFound();
            }

            if (!int.TryParse(userId, out var userIdInt))
            {
                _logger.LogError("Unable to parse user ID {UserId} to integer", userId);
                return NotFound();
            }

            var user = await _dbContext.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Id == userIdInt);
            
            if (user == null)
            {
                return NotFound();
            }

            // For now, we'll use default values. In a real application,
            // you might store these in a separate UserSettings entity
            var model = new UserSettingsViewModel
            {
                EmailNotifications = true,
                SmsNotifications = false,
                DarkMode = false,
                Language = "en",
                TimeZone = "UTC",
                TwoFactorAuthentication = await _userManager.GetTwoFactorEnabledAsync(user)
            };

            return View(model);
        }

        // POST: Account/Settings
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Settings(UserSettingsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return NotFound();
            }

            if (!int.TryParse(userId, out var userIdInt))
            {
                _logger.LogError("Unable to parse user ID {UserId} to integer", userId);
                return NotFound();
            }

            var user = await _dbContext.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Id == userIdInt);
            
            if (user == null)
            {
                return NotFound();
            }

            // Update two-factor authentication setting
            await _userManager.SetTwoFactorEnabledAsync(user, model.TwoFactorAuthentication);

            // In a real application, you would save other settings to a UserSettings entity
            // For now, we'll just show a success message

            _logger.LogInformation("User settings updated successfully");
            TempData["SuccessMessage"] = "Your settings have been updated successfully.";
            return RedirectToAction(nameof(Settings));
        }

        // Helper method
        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

                private async Task<ClaimsPrincipal> AddTenantClaimsAsync(ApplicationUser user)
        {
            var principal = await _signInManager.CreateUserPrincipalAsync(user);
            var identity = principal.Identities.First();

            if (user.TenantId.HasValue)
            {
                var tenant = await _dbContext.Tenants.FirstOrDefaultAsync(t => t.Id == user.TenantId);
                if (tenant != null)
                {
                    // Set tenant context for the current request
                    _tenantContext.SetTenant(tenant.Id, tenant.Name, tenant.DatabaseName);
                    
                    // Add claims for future requests
                    identity.AddClaim(new Claim("TenantId", tenant.Id.ToString()));
                    identity.AddClaim(new Claim("TenantName", tenant.Name));
                    if (!string.IsNullOrWhiteSpace(tenant.DatabaseName))
                        identity.AddClaim(new Claim("TenantDatabase", tenant.DatabaseName));
                }
            }

            return principal;
        }

        private Task LogSuperAdminAction(string action, object? data = null)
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
    }
}
