using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FeeManagerDomain.Identity;
using FeeManagerInfrastructure.Data;
using FeeManagerInfrastructure.Tenancy;
using FeeManagerWeb.Models;

namespace FeeManagerWeb.Controllers
{
    [Authorize(Roles = "SuperAdmin,TenantAdmin")]
    public class UserManagementController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly FeeManagerDbContext _context;
        private readonly ITenantContext _tenantContext;
        private readonly ILogger<UserManagementController> _logger;

        public UserManagementController(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            FeeManagerDbContext context,
            ITenantContext tenantContext,
            ILogger<UserManagementController> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
            _tenantContext = tenantContext;
            _logger = logger;
        }

        // GET: UserManagement
        public async Task<IActionResult> Index()
        {
            var users = new List<ApplicationUser>();

            if (User.IsInRole("SuperAdmin"))
            {
                // SuperAdmin can see all users
                users = await _context.Users
                    .IgnoreQueryFilters()
                    .Include(u => u.Tenant)
                    .Include(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                    .OrderBy(u => u.LastName)
                    .ThenBy(u => u.FirstName)
                    .ToListAsync();
            }
            else if (User.IsInRole("TenantAdmin"))
            {
                // TenantAdmin can only see users in their tenant
                users = await _context.Users
                    .Where(u => u.TenantId == _tenantContext.CurrentTenantId)
                    .Include(u => u.Tenant)
                    .Include(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                    .OrderBy(u => u.LastName)
                    .ThenBy(u => u.FirstName)
                    .ToListAsync();
            }

            return View(users);
        }

        // GET: UserManagement/Details/5
        [Authorize(Roles = "TenantAdmin,SuperAdmin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            ApplicationUser? user = null;

            if (User.IsInRole("SuperAdmin"))
            {
                // SuperAdmin can view any user
                user = await _context.Users
                    .IgnoreQueryFilters()
                    .Include(u => u.Tenant)
                    .Include(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                    .FirstOrDefaultAsync(u => u.Id == id);
            }
            else if (User.IsInRole("TenantAdmin"))
            {
                // TenantAdmin can only view users in their tenant
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser?.TenantId != null)
                {
                    user = await _context.Users
                        .Include(u => u.Tenant)
                        .Include(u => u.UserRoles)
                            .ThenInclude(ur => ur.Role)
                        .FirstOrDefaultAsync(u => u.Id == id && u.TenantId == currentUser.TenantId);
                }
            }

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // GET: UserManagement/Edit/5
        [Authorize(Roles = "TenantAdmin,SuperAdmin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            ApplicationUser? user = null;

            if (User.IsInRole("SuperAdmin"))
            {
                // SuperAdmin can edit any user
                user = await _context.Users
                    .IgnoreQueryFilters()
                    .Include(u => u.Tenant)
                    .Include(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                    .FirstOrDefaultAsync(u => u.Id == id);
            }
            else if (User.IsInRole("TenantAdmin"))
            {
                // TenantAdmin can only edit users in their tenant (except other TenantAdmins)
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser?.TenantId != null)
                {
                    user = await _context.Users
                        .Include(u => u.Tenant)
                        .Include(u => u.UserRoles)
                            .ThenInclude(ur => ur.Role)
                        .FirstOrDefaultAsync(u => u.Id == id && u.TenantId == currentUser.TenantId);
                    
                    // Check if user is TenantAdmin - prevent editing
                    if (user != null)
                    {
                        var userRoles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
                        if (userRoles.Contains("TenantAdmin"))
                        {
                            TempData["Error"] = "Cannot edit Tenant Admin users.";
                            return RedirectToAction(nameof(Index));
                        }
                    }
                }
            }

            if (user == null)
            {
                return NotFound();
            }

            var model = new EditUserViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                EmployeeNumber = user.EmployeeNumber,
                IsActive = user.IsActive,
                TenantId = user.TenantId ?? 0,
                TenantName = user.Tenant?.Name ?? "Global",
                SelectedRoles = user.UserRoles.Select(ur => ur.Role.Name!).ToList()
            };

            // Get available roles based on current user permissions
            if (User.IsInRole("SuperAdmin"))
            {
                model.AvailableRoles = await _roleManager.Roles
                    .Where(r => r.Name != null && r.Name != "SuperAdmin")
                    .Select(r => r.Name!)
                    .ToListAsync();
            }
            else if (User.IsInRole("TenantAdmin"))
            {
                model.AvailableRoles = await _roleManager.Roles
                    .Where(r => r.Name != "SuperAdmin" && r.Name != "TenantAdmin" && r.Name != null)
                    .Select(r => r.Name!)
                    .ToListAsync();
            }

            return View(model);
        }

        // POST: UserManagement/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "TenantAdmin,SuperAdmin")]
        public async Task<IActionResult> Edit(int id, EditUserViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var user = await _userManager.FindByIdAsync(id.ToString());
                    if (user == null)
                    {
                        return NotFound();
                    }

                    // Check permissions
                    if (User.IsInRole("TenantAdmin") && !User.IsInRole("SuperAdmin"))
                    {
                        var currentUser = await _userManager.GetUserAsync(User);
                        if (currentUser?.TenantId != user.TenantId)
                        {
                            return Forbid();
                        }

                        // Check if trying to edit TenantAdmin
                        var userRoles = await _userManager.GetRolesAsync(user);
                        if (userRoles.Contains("TenantAdmin"))
                        {
                            TempData["Error"] = "Cannot edit Tenant Admin users.";
                            return RedirectToAction(nameof(Index));
                        }
                    }

                    // Update user properties
                    user.FirstName = model.FirstName;
                    user.LastName = model.LastName;
                    user.Email = model.Email;
                    user.UserName = model.Email;
                    user.EmployeeNumber = model.EmployeeNumber;
                    user.IsActive = model.IsActive;

                    var updateResult = await _userManager.UpdateAsync(user);
                    if (!updateResult.Succeeded)
                    {
                        foreach (var error in updateResult.Errors)
                        {
                            ModelState.AddModelError("", error.Description);
                        }
                        return View(await RepopulateEditUserModel(model));
                    }

                    // Update roles if current user has permission
                    if (model.SelectedRoles != null)
                    {
                        var currentRoles = await _userManager.GetRolesAsync(user);
                        var rolesToRemove = currentRoles.Except(model.SelectedRoles).ToList();
                        var rolesToAdd = model.SelectedRoles.Except(currentRoles).ToList();

                        if (rolesToRemove.Any())
                        {
                            await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
                        }

                        if (rolesToAdd.Any())
                        {
                            await _userManager.AddToRolesAsync(user, rolesToAdd);
                        }
                    }

                    TempData["Success"] = "User updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error updating user {model.Email}");
                    ModelState.AddModelError("", "An error occurred while updating the user.");
                }
            }

            return View(await RepopulateEditUserModel(model));
        }

        // GET: UserManagement/CreateUser
        public async Task<IActionResult> CreateUser(int? tenantId = null)
        {
            var model = new CreateUserViewModel();

            if (User.IsInRole("SuperAdmin"))
            {
                // SuperAdmin can select tenant and assign any role
                model.Tenants = await _context.Tenants
                    .Where(t => t.IsActive)
                    .Select(t => new { t.Id, t.Name })
                    .ToDictionaryAsync(t => t.Id, t => t.Name);

                model.Roles = await _roleManager.Roles
                    .Where(r => r.Name != "SuperAdmin" && r.Name != null) // Don't allow creating SuperAdmin users
                    .Select(r => new { Id = r.Name!, Name = r.Name! })
                    .ToDictionaryAsync(r => r.Id, r => r.Name);

                if (tenantId.HasValue)
                {
                    model.TenantId = tenantId.Value;
                }
            }
            else if (User.IsInRole("TenantAdmin"))
            {
                // TenantAdmin can only create users in their tenant
                model.TenantId = _tenantContext.CurrentTenantId ?? 0;
                model.Tenants = new Dictionary<int, string>
                {
                    { model.TenantId, await GetTenantNameAsync(model.TenantId) }
                };

                model.Roles = await _roleManager.Roles
                    .Where(r => r.Name != "SuperAdmin" && r.Name != "TenantAdmin" && r.Name != null) // Limited roles
                    .Select(r => new { Id = r.Name!, Name = r.Name! })
                    .ToDictionaryAsync(r => r.Id, r => r.Name);
            }

            return View(model);
        }

        // POST: UserManagement/CreateUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(CreateUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Validate tenant access
                    if (User.IsInRole("TenantAdmin") && model.TenantId != _tenantContext.CurrentTenantId)
                    {
                        ModelState.AddModelError("", "You can only create users in your own tenant.");
                        return await RepopulateCreateUserView(model);
                    }

                    var user = new ApplicationUser
                    {
                        UserName = model.Email,
                        Email = model.Email,
                        EmailConfirmed = true,
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        EmployeeNumber = model.EmployeeNumber,
                        TenantId = model.TenantId,
                        IsActive = true,
                        CreatedDate = DateTime.UtcNow
                    };

                    var result = await _userManager.CreateAsync(user, model.Password);
                    
                    if (result.Succeeded)
                    {
                        // Assign role
                        if (!string.IsNullOrEmpty(model.SelectedRole))
                        {
                            await _userManager.AddToRoleAsync(user, model.SelectedRole);
                        }

                        _logger.LogInformation($"User '{model.Email}' created successfully in tenant {model.TenantId}");
                        
                        TempData["SuccessMessage"] = $"User '{model.Email}' has been created successfully.";
                        return RedirectToAction(nameof(Index));
                    }

                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error creating user '{model.Email}'");
                    ModelState.AddModelError("", "An error occurred while creating the user. Please try again.");
                }
            }

            return await RepopulateCreateUserView(model);
        }

        // GET: UserManagement/CreateTenantAdmin/5
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> CreateTenantAdmin(int? tenantId)
        {
            if (tenantId == null)
            {
                return NotFound();
            }

            var tenant = await _context.Tenants.FindAsync(tenantId);
            if (tenant == null)
            {
                return NotFound();
            }

            var model = new CreateTenantAdminViewModel
            {
                TenantId = tenant.Id,
                TenantName = tenant.Name
            };

            return View(model);
        }

        // POST: UserManagement/CreateTenantAdmin
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTenantAdmin(CreateTenantAdminViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var user = new ApplicationUser
                    {
                        UserName = model.Email,
                        Email = model.Email,
                        EmailConfirmed = true,
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        EmployeeNumber = model.EmployeeNumber,
                        TenantId = model.TenantId,
                        IsActive = true,
                        CreatedDate = DateTime.UtcNow
                    };

                    var result = await _userManager.CreateAsync(user, model.Password);
                    
                    if (result.Succeeded)
                    {
                        // Assign TenantAdmin role
                        await _userManager.AddToRoleAsync(user, "TenantAdmin");

                        _logger.LogInformation($"TenantAdmin '{model.Email}' created successfully for tenant {model.TenantId}");
                        
                        TempData["SuccessMessage"] = $"Tenant Administrator '{model.Email}' has been created successfully.";
                        return RedirectToAction("Details", "Tenant", new { id = model.TenantId });
                    }

                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error creating tenant admin '{model.Email}'");
                    ModelState.AddModelError("", "An error occurred while creating the tenant administrator. Please try again.");
                }
            }

            // Repopulate tenant name if validation fails
            if (model.TenantId > 0)
            {
                model.TenantName = await GetTenantNameAsync(model.TenantId);
            }

            return View(model);
        }

        private async Task<IActionResult> RepopulateCreateUserView(CreateUserViewModel model)
        {
            if (User.IsInRole("SuperAdmin"))
            {
                model.Tenants = await _context.Tenants
                    .Where(t => t.IsActive)
                    .Select(t => new { t.Id, t.Name })
                    .ToDictionaryAsync(t => t.Id, t => t.Name);

                model.Roles = await _roleManager.Roles
                    .Where(r => r.Name != "SuperAdmin" && r.Name != null)
                    .Select(r => new { Id = r.Name!, Name = r.Name! })
                    .ToDictionaryAsync(r => r.Id, r => r.Name);
            }
            else if (User.IsInRole("TenantAdmin"))
            {
                model.TenantId = _tenantContext.CurrentTenantId ?? 0;
                model.Tenants = new Dictionary<int, string>
                {
                    { model.TenantId, await GetTenantNameAsync(model.TenantId) }
                };

                model.Roles = await _roleManager.Roles
                    .Where(r => r.Name != "SuperAdmin" && r.Name != "TenantAdmin" && r.Name != null)
                    .Select(r => new { Id = r.Name!, Name = r.Name! })
                    .ToDictionaryAsync(r => r.Id, r => r.Name);
            }

            return View("CreateUser", model);
        }

        // POST: UserManagement/ResetPassword/5
        [HttpPost]
        [Authorize(Roles = "TenantAdmin,SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(int id, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                return Json(new { success = false, message = "User not found." });
            }

            // Check if current user is trying to reset a TenantAdmin password and they're not SuperAdmin
            var userRoles = await _userManager.GetRolesAsync(user);
            if (userRoles.Contains("TenantAdmin") && !User.IsInRole("SuperAdmin"))
            {
                return Json(new { success = false, message = "Cannot reset password for Tenant Admin users." });
            }

            // For TenantAdmin users, ensure they can only reset passwords for users in their tenant
            if (User.IsInRole("TenantAdmin") && !User.IsInRole("SuperAdmin"))
            {
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser == null || user.TenantId != currentUser.TenantId)
                {
                    return Json(new { success = false, message = "Access denied." });
                }
            }

            try
            {
                // Generate password reset token and reset password
                var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                var result = await _userManager.ResetPasswordAsync(user, resetToken, newPassword);

                if (result.Succeeded)
                {
                    _logger.LogInformation($"Password reset for user '{user.Email}' by {User.Identity?.Name}");
                    return Json(new { success = true, message = "Password reset successfully." });
                }

                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return Json(new { success = false, message = $"Failed to reset password: {errors}" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error resetting password for user {user.Email}");
                return Json(new { success = false, message = "An error occurred while resetting the password." });
            }
        }

        // POST: UserManagement/ToggleUserStatus/5
        [HttpPost]
        [Authorize(Roles = "TenantAdmin,SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                return Json(new { success = false, message = "User not found." });
            }

            // Prevent disabling TenantAdmin users
            var userRoles = await _userManager.GetRolesAsync(user);
            if (userRoles.Contains("TenantAdmin"))
            {
                return Json(new { success = false, message = "Cannot disable Tenant Admin users." });
            }

            // For TenantAdmin users, ensure they can only toggle users in their tenant
            if (User.IsInRole("TenantAdmin") && !User.IsInRole("SuperAdmin"))
            {
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser == null || user.TenantId != currentUser.TenantId)
                {
                    return Json(new { success = false, message = "Access denied." });
                }
            }

            try
            {
                user.IsActive = !user.IsActive;
                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    var status = user.IsActive ? "activated" : "deactivated";
                    _logger.LogInformation($"User '{user.Email}' {status} by {User.Identity?.Name}");
                    return Json(new { success = true, message = $"User {status} successfully.", isActive = user.IsActive });
                }

                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return Json(new { success = false, message = $"Failed to update user status: {errors}" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating status for user {user.Email}");
                return Json(new { success = false, message = "An error occurred while updating user status." });
            }
        }

        // POST: UserManagement/Delete/5
        [HttpPost]
        [Authorize(Roles = "TenantAdmin,SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                return Json(new { success = false, message = "User not found." });
            }

            // Prevent deleting TenantAdmin users
            var userRoles = await _userManager.GetRolesAsync(user);
            if (userRoles.Contains("TenantAdmin"))
            {
                return Json(new { success = false, message = "Cannot delete Tenant Admin users." });
            }

            // For TenantAdmin users, ensure they can only delete users in their tenant
            if (User.IsInRole("TenantAdmin") && !User.IsInRole("SuperAdmin"))
            {
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser == null || user.TenantId != currentUser.TenantId)
                {
                    return Json(new { success = false, message = "Access denied." });
                }
            }

            try
            {
                var result = await _userManager.DeleteAsync(user);

                if (result.Succeeded)
                {
                    _logger.LogInformation($"User '{user.Email}' deleted by {User.Identity?.Name}");
                    return Json(new { success = true, message = "User deleted successfully." });
                }

                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return Json(new { success = false, message = $"Failed to delete user: {errors}" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting user {user.Email}");
                return Json(new { success = false, message = "An error occurred while deleting the user." });
            }
        }

        private async Task<string> GetTenantNameAsync(int tenantId)
        {
            var tenant = await _context.Tenants.FindAsync(tenantId);
            return tenant?.Name ?? "Unknown";
        }

        private async Task<EditUserViewModel> RepopulateEditUserModel(EditUserViewModel model)
        {
            if (User.IsInRole("SuperAdmin"))
            {
                model.AvailableRoles = await _roleManager.Roles
                    .Where(r => r.Name != null)
                    .Select(r => r.Name!)
                    .ToListAsync();
            }
            else if (User.IsInRole("TenantAdmin"))
            {
                model.AvailableRoles = await _roleManager.Roles
                    .Where(r => r.Name != "SuperAdmin" && r.Name != "TenantAdmin" && r.Name != null)
                    .Select(r => r.Name!)
                    .ToListAsync();
            }

            return model;
        }
    }
}
