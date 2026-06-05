using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FeeManagerDomain.Tenancy;
using FeeManagerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;
using FeeManagerWeb.Models;

namespace FeeManagerWeb.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class TenantController : Controller
    {
        private readonly FeeManagerDbContext _context;
        private readonly ILogger<TenantController> _logger;

        public TenantController(FeeManagerDbContext context, ILogger<TenantController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Tenant
        public async Task<IActionResult> Index()
        {
            var tenants = await _context.Tenants
                .OrderBy(t => t.Name)
                .ToListAsync();
            
            return View(tenants);
        }

        // GET: Tenant/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tenant = await _context.Tenants
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (tenant == null)
            {
                return NotFound();
            }

            return View(tenant);
        }

        // GET: Tenant/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Tenant/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTenantViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var tenant = Tenant.Create(
                        model.Name,
                        string.IsNullOrWhiteSpace(model.DatabaseName) 
                            ? $"FeeManager_{model.Name.Replace(" ", "_")}" 
                            : model.DatabaseName,
                        model.ContactEmail,
                        model.SubscriptionType
                    );

                    // Update additional settings if provided
                    if (!string.IsNullOrWhiteSpace(model.TimeZone) || 
                        !string.IsNullOrWhiteSpace(model.Currency))
                    {
                        tenant.UpdateSettings(
                            timeZone: model.TimeZone,
                            currency: model.Currency
                        );
                    }

                    _context.Tenants.Add(tenant);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation($"Tenant '{model.Name}' created successfully by SuperAdmin");
                    
                    TempData["SuccessMessage"] = $"Tenant '{model.Name}' has been created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error creating tenant '{model.Name}'");
                    ModelState.AddModelError("", "An error occurred while creating the tenant. Please try again.");
                }
            }

            return View(model);
        }

        // GET: Tenant/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tenant = await _context.Tenants.FindAsync(id);
            if (tenant == null)
            {
                return NotFound();
            }

            var model = new EditTenantViewModel
            {
                Id = tenant.Id,
                Name = tenant.Name,
                ContactEmail = tenant.ContactEmail,
                SubscriptionType = tenant.SubscriptionType,
                TimeZone = tenant.TimeZone ?? string.Empty,
                Currency = tenant.Currency ?? string.Empty,
                IsActive = tenant.IsActive
            };

            return View(model);
        }

        // POST: Tenant/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditTenantViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var tenant = await _context.Tenants.FindAsync(id);
                    if (tenant == null)
                    {
                        return NotFound();
                    }

                    // Update tenant properties
                    tenant.UpdateDetails(model.Name, model.ContactEmail);
                    tenant.UpdateSubscription(model.SubscriptionType);
                    
                    // Update settings
                    tenant.UpdateSettings(
                        timeZone: model.TimeZone,
                        currency: model.Currency
                    );

                    if (model.IsActive != tenant.IsActive)
                    {
                        if (model.IsActive)
                            tenant.Activate();
                        else
                            tenant.Deactivate();
                    }

                    await _context.SaveChangesAsync();
                    
                    _logger.LogInformation($"Tenant '{tenant.Name}' updated successfully by SuperAdmin");
                    
                    TempData["SuccessMessage"] = $"Tenant '{tenant.Name}' has been updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await TenantExists(model.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error updating tenant with ID {id}");
                    ModelState.AddModelError("", "An error occurred while updating the tenant. Please try again.");
                }
            }

            return View(model);
        }

        // GET: Tenant/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tenant = await _context.Tenants
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (tenant == null)
            {
                return NotFound();
            }

            return View(tenant);
        }

        // POST: Tenant/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var tenant = await _context.Tenants.FindAsync(id);
                if (tenant != null)
                {
                    _context.Tenants.Remove(tenant);
                    await _context.SaveChangesAsync();
                    
                    _logger.LogInformation($"Tenant '{tenant.Name}' deleted successfully by SuperAdmin");
                    TempData["SuccessMessage"] = $"Tenant '{tenant.Name}' has been deleted successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Tenant not found.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting tenant with ID {id}");
                TempData["ErrorMessage"] = "An error occurred while deleting the tenant. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> TenantExists(int id)
        {
            return await _context.Tenants.AnyAsync(e => e.Id == id);
        }
    }
}
