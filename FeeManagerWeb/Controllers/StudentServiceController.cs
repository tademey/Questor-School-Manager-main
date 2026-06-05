using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FeeManagerApplication.StudentServices.Queries.GetServiceCatalogue;
using FeeManagerApplication.StudentServices.Queries.GetStudentServiceById;
using FeeManagerApplication.StudentServices.Queries.GetServiceBillingRules;
using FeeManagerApplication.StudentServices.Queries.GetRecentSubscriptions;
using FeeManagerApplication.StudentServices.Commands.CreateStudentService;
using FeeManagerApplication.StudentServices.Commands.UpdateStudentService;
using FeeManagerApplication.StudentServices.Commands.ActivateStudentService;
using FeeManagerApplication.StudentServices.Commands.DeactivateStudentService;
using FeeManagerApplication.StudentServices.Commands.CreateServiceBillingRule;
using FeeManagerApplication.StudentServices.Commands.UpdateServiceBillingRule;
using FeeManagerApplication.StudentServices.Commands.DeleteServiceBillingRule;
using FeeManagerDomain.StudentServices;
using FeeManagerWeb.Models;

namespace FeeManagerWeb.Controllers;

[Authorize]
public class StudentServiceController : Controller
{
    private readonly IMediator _mediator;

    public StudentServiceController(IMediator mediator) => _mediator = mediator;

    public async Task<IActionResult> Index()
    {
        var services = await _mediator.Send(new GetServiceCatalogueQuery());
        return View(services);
    }

    public async Task<IActionResult> Dashboard()
    {
        var services = await _mediator.Send(new GetServiceCatalogueQuery());
        var active = services.Where(s => s.IsActive).ToList();
        var recent = await _mediator.Send(new GetRecentSubscriptionsQuery(5));

        var dash = new ServicesDashboardViewModel
        {
            TotalServices = services.Count,
            ActiveServices = active.Count,
            ActiveSubscriptions = active.Sum(s => s.ActiveSubscriptionCount),
            RecentSubscriptions = recent
        };

        ViewBag.DashboardData = dash;
        return View();
    }

    public IActionResult Create()
    {
        ViewBag.Categories = GetServiceCategories();
        ViewBag.BillingFrequencies = GetBillingFrequencies();
        return View(new CreateStudentServiceViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateStudentServiceViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = GetServiceCategories();
            ViewBag.BillingFrequencies = GetBillingFrequencies();
            return View(model);
        }

        try
        {
            await _mediator.Send(new CreateStudentServiceCommand(
                model.Category, model.Name, model.BasePrice, model.BillingFrequency, model.Description));

            TempData["SuccessMessage"] = "Service created successfully!";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"Error creating service: {ex.Message}");
            ViewBag.Categories = GetServiceCategories();
            ViewBag.BillingFrequencies = GetBillingFrequencies();
            return View(model);
        }
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var service = await _mediator.Send(new GetStudentServiceByIdQuery(id));
        if (service == null) return NotFound();

        var billingRules = await _mediator.Send(new GetServiceBillingRulesQuery(id));
        ViewBag.BillingRules = billingRules;
        return View(service);
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var service = await _mediator.Send(new GetStudentServiceByIdQuery(id));
        if (service == null) return NotFound();

        var model = new UpdateStudentServiceViewModel
        {
            Name = service.Name,
            Description = service.Description,
            BasePrice = service.BasePrice,
            BillingFrequency = Enum.Parse<BillingFrequency>(service.BillingFrequency)
        };

        ViewBag.Categories = GetServiceCategories();
        ViewBag.BillingFrequencies = GetBillingFrequencies();
        ViewBag.ServiceId = id;
        ViewBag.ServiceCategory = service.Category;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, UpdateStudentServiceViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = GetServiceCategories();
            ViewBag.BillingFrequencies = GetBillingFrequencies();
            ViewBag.ServiceId = id;
            return View(model);
        }

        try
        {
            await _mediator.Send(new UpdateStudentServiceCommand(
                new StudentServiceId(id), model.Name, model.BasePrice, model.BillingFrequency, model.Description));

            TempData["SuccessMessage"] = "Service updated successfully!";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"Error updating service: {ex.Message}");
            ViewBag.Categories = GetServiceCategories();
            ViewBag.BillingFrequencies = GetBillingFrequencies();
            ViewBag.ServiceId = id;
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(Guid id)
    {
        try
        {
            await _mediator.Send(new ActivateStudentServiceCommand(new StudentServiceId(id)));
            TempData["SuccessMessage"] = "Service activated successfully!";
        }
        catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        try
        {
            await _mediator.Send(new DeactivateStudentServiceCommand(new StudentServiceId(id)));
            TempData["SuccessMessage"] = "Service deactivated successfully!";
        }
        catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; }

        return RedirectToAction(nameof(Details), new { id });
    }

    // ─── Billing Rules ────────────────────────────────────────────────────────

    public async Task<IActionResult> BillingRules(Guid serviceId)
    {
        var service = await _mediator.Send(new GetStudentServiceByIdQuery(serviceId));
        if (service == null) return NotFound();

        var rules = await _mediator.Send(new GetServiceBillingRulesQuery(serviceId));
        ViewBag.Service = service;
        return View(rules);
    }

    public async Task<IActionResult> CreateBillingRule(Guid serviceId)
    {
        var service = await _mediator.Send(new GetStudentServiceByIdQuery(serviceId));
        if (service == null) return NotFound();

        ViewBag.Service = service;
        ViewBag.RuleTypes = GetBillingRuleTypes();
        return View(new CreateBillingRuleViewModel { StudentServiceId = serviceId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBillingRule(CreateBillingRuleViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var svc = await _mediator.Send(new GetStudentServiceByIdQuery(model.StudentServiceId));
            ViewBag.Service = svc;
            ViewBag.RuleTypes = GetBillingRuleTypes();
            return View(model);
        }

        try
        {
            await _mediator.Send(new CreateServiceBillingRuleCommand(
                model.StudentServiceId, model.RuleName, model.RuleType,
                model.ConditionKey, model.FixedPrice, model.DiscountPercentage,
                model.DiscountAmount, model.Description, model.Priority));

            TempData["SuccessMessage"] = "Billing rule created successfully!";
            return RedirectToAction(nameof(BillingRules), new { serviceId = model.StudentServiceId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"Error: {ex.Message}");
            var svc = await _mediator.Send(new GetStudentServiceByIdQuery(model.StudentServiceId));
            ViewBag.Service = svc;
            ViewBag.RuleTypes = GetBillingRuleTypes();
            return View(model);
        }
    }

    public async Task<IActionResult> EditBillingRule(Guid serviceId, Guid ruleId)
    {
        var service = await _mediator.Send(new GetStudentServiceByIdQuery(serviceId));
        if (service == null) return NotFound();

        var rules = await _mediator.Send(new GetServiceBillingRulesQuery(serviceId));
        var rule = rules.FirstOrDefault(r => r.Id == ruleId);
        if (rule == null) return NotFound();

        var model = new UpdateBillingRuleViewModel
        {
            StudentServiceId = serviceId,
            RuleId = ruleId,
            RuleName = rule.RuleName,
            Description = rule.RuleDescription,
            RuleType = Enum.Parse<BillingRuleType>(rule.RuleType),
            ConditionKey = rule.ConditionKey,
            FixedPrice = rule.FixedPrice,
            DiscountPercentage = rule.DiscountPercentage,
            DiscountAmount = rule.DiscountAmount,
            Priority = rule.Priority,
            IsActive = rule.IsActive
        };

        ViewBag.Service = service;
        ViewBag.RuleTypes = GetBillingRuleTypes();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditBillingRule(UpdateBillingRuleViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var svc = await _mediator.Send(new GetStudentServiceByIdQuery(model.StudentServiceId));
            ViewBag.Service = svc;
            ViewBag.RuleTypes = GetBillingRuleTypes();
            return View(model);
        }

        try
        {
            await _mediator.Send(new UpdateServiceBillingRuleCommand(
                model.StudentServiceId, model.RuleId, model.RuleName, model.RuleType,
                model.ConditionKey, model.FixedPrice, model.DiscountPercentage,
                model.DiscountAmount, model.Description, model.Priority, model.IsActive));

            TempData["SuccessMessage"] = "Billing rule updated successfully!";
            return RedirectToAction(nameof(BillingRules), new { serviceId = model.StudentServiceId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"Error: {ex.Message}");
            var svc = await _mediator.Send(new GetStudentServiceByIdQuery(model.StudentServiceId));
            ViewBag.Service = svc;
            ViewBag.RuleTypes = GetBillingRuleTypes();
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBillingRule(Guid serviceId, Guid ruleId)
    {
        try
        {
            await _mediator.Send(new DeleteServiceBillingRuleCommand(serviceId, ruleId));
            TempData["SuccessMessage"] = "Billing rule deleted.";
        }
        catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; }

        return RedirectToAction(nameof(BillingRules), new { serviceId });
    }

    // ─── Helpers ──────────────────────────────────────────────────────────────

    private static IEnumerable<object> GetServiceCategories() =>
        Enum.GetValues<ServiceCategory>().Select(c => new { Value = (int)c, Text = c.ToString() });

    private static IEnumerable<object> GetBillingFrequencies() =>
        Enum.GetValues<BillingFrequency>().Select(f => new { Value = (int)f, Text = f.ToString() });

    private static IEnumerable<object> GetBillingRuleTypes() =>
        Enum.GetValues<BillingRuleType>().Select(r => new { Value = (int)r, Text = r.ToString() });
}
