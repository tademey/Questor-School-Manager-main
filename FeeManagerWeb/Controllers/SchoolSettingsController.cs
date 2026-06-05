using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FeeManagerInfrastructure.Data;
using FeeManagerInfrastructure.Tenancy;
using FeeManagerWeb.Models;
using FeeManagerWeb.Services;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerWeb.Controllers
{
    [Authorize(Roles = "TenantAdmin,SuperAdmin")]
    public class SchoolSettingsController : Controller
    {
        private readonly FeeManagerDbContext _context;
        private readonly ITenantContext _tenantContext;
        private readonly ICurrencyService _currencyService;

        public SchoolSettingsController(FeeManagerDbContext context, ITenantContext tenantContext, ICurrencyService currencyService)
        {
            _context = context;
            _tenantContext = tenantContext;
            _currencyService = currencyService;
        }

        // GET: SchoolSettings
        public async Task<IActionResult> Index()
        {
            var currentTenantId = _tenantContext.CurrentTenantId;
            if (!currentTenantId.HasValue)
            {
                TempData["ErrorMessage"] = "No tenant context available.";
                return RedirectToAction("Index", "Home");
            }

            var tenant = await _context.Tenants
                .FirstOrDefaultAsync(t => t.Id == currentTenantId.Value);

            if (tenant == null)
            {
                TempData["ErrorMessage"] = "Tenant not found.";
                return RedirectToAction("Index", "Home");
            }

            var model = new SchoolSettingsViewModel
            {
                SchoolName = tenant.SchoolName,
                Address = tenant.Address,
                City = tenant.City,
                State = tenant.State,
                PostalCode = tenant.PostalCode,
                Country = tenant.Country,
                Phone = tenant.Phone,
                Fax = tenant.Fax,
                Email = tenant.Email,
                Website = tenant.Website,
                PrincipalName = tenant.PrincipalName,
                PrincipalEmail = tenant.PrincipalEmail,
                PrincipalPhone = tenant.PrincipalPhone,
                RegistrationNumber = tenant.RegistrationNumber,
                TaxNumber = tenant.TaxNumber,
                Motto = tenant.Motto,
                Description = tenant.Description,
                TimeZone = tenant.TimeZone ?? "UTC",
                Currency = tenant.Currency ?? "USD"
            };

            // Pass available currencies to the view
            ViewBag.AvailableCurrencies = _currencyService.GetAvailableCurrencies();

            return View(model);
        }

        // POST: SchoolSettings
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SchoolSettingsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var currentTenantId = _tenantContext.CurrentTenantId;
            if (!currentTenantId.HasValue)
            {
                TempData["ErrorMessage"] = "No tenant context available.";
                return RedirectToAction("Index", "Home");
            }

            try
            {
                var tenant = await _context.Tenants
                    .FirstOrDefaultAsync(t => t.Id == currentTenantId.Value);

                if (tenant == null)
                {
                    TempData["ErrorMessage"] = "Tenant not found.";
                    return View(model);
                }

                tenant.UpdateSchoolInformation(
                    model.SchoolName,
                    model.Address,
                    model.City,
                    model.State,
                    model.PostalCode,
                    model.Country,
                    model.Phone,
                    model.Fax,
                    model.Email,
                    model.Website,
                    model.PrincipalName,
                    model.PrincipalEmail,
                    model.PrincipalPhone,
                    model.RegistrationNumber,
                    model.TaxNumber,
                    model.Motto,
                    model.Description
                );

                // Update regional settings
                tenant.UpdateSettings(model.TimeZone, model.Currency);

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "School information updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error updating school information: {ex.Message}";
                return View(model);
            }
        }
    }
}