using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using FeeManagerApplication.AcademicPeriod.Queries.GetAllAcademicTerms;
using FeeManagerApplication.AcademicPeriod.Queries.GetCurrentAcademicTerm;
using FeeManagerApplication.Students.Queries.GetStudent;
using FeeManagerApplication.Students.Queries.GetStudentList;
using FeeManagerApplication.StudentServices.Queries.GetServiceCatalogue;
using FeeManagerApplication.StudentServices.Queries.GetSubscriptionById;
using FeeManagerApplication.StudentServices.Queries.GetAllSubscriptionsForStudent;
using FeeManagerApplication.StudentServices.Queries.GetSubscriptionsForTerm;
using FeeManagerApplication.StudentServices.Commands.SubscribeStudentToService;
using FeeManagerApplication.StudentServices.Commands.SuspendSubscription;
using FeeManagerApplication.StudentServices.Commands.ReinstateSubscription;
using FeeManagerApplication.StudentServices.Commands.CancelSubscription;
using FeeManagerApplication.StudentServices.Commands.UpdateSubscriptionCustomPrice;
using FeeManagerApplication.StudentServices.Commands.BulkBillSubscriptionsForTerm;
using FeeManagerApplication.StudentServices.Commands.RenewSubscriptionsForTerm;
using FeeManagerApplication.StudentServices.Commands.ResetSubscriptionBillingFlags;
using FeeManagerApplication.StudentServices.Commands.BillSubscriptionForTerm;
using FeeManagerApplication.StudentServices.DTOs;
using FeeManagerDomain.Students;
using FeeManagerWeb.Models;

namespace FeeManagerWeb.Controllers;

[Authorize]
public class StudentServiceSubscriptionController : Controller
{
    private readonly IMediator _mediator;

    public StudentServiceSubscriptionController(IMediator mediator) => _mediator = mediator;

    // GET: /StudentServiceSubscription?studentId=...&serviceId=...&termId=...
    public async Task<IActionResult> Index(Guid? studentId, Guid? serviceId, Guid? termId)
    {
        IReadOnlyList<ServiceSubscriptionDTO> subscriptions;

        if (studentId.HasValue)
        {
            subscriptions = await _mediator.Send(new GetAllSubscriptionsForStudentQuery(studentId.Value));
            var student = await _mediator.Send(new GetStudentQuery(new StudentId(studentId.Value)));
            ViewBag.FilterType = "Student";
            ViewBag.FilterValue = student != null
                ? $"{student.LastName} {student.FirstName} ({student.StudentNumber})"
                : $"Student #{studentId}";
            ViewBag.StudentId = studentId;
        }
        else if (serviceId.HasValue)
        {
            var term = termId.HasValue
                ? await _mediator.Send(new GetAllAcademicTermsQuery()) is { } allTerms
                    ? allTerms.FirstOrDefault(t => t.Id == termId.Value)
                    : null
                : await _mediator.Send(new GetCurrentAcademicTermQuery());

            if (term == null)
            {
                ViewBag.FilterType = "Service";
                ViewBag.FilterValue = $"Service #{serviceId}";
                subscriptions = Array.Empty<ServiceSubscriptionDTO>();
                TempData["WarningMessage"] = "No academic term found. Set a current term or specify a term.";
            }
            else
            {
                subscriptions = await _mediator.Send(new GetSubscriptionsForTermQuery(term.Id, serviceId));
                ViewBag.FilterType = "Service";
                ViewBag.FilterValue = $"Service subscriptions for {term.TermFullName}";
            }
            ViewBag.ServiceId = serviceId;
        }
        else
        {
            subscriptions = Array.Empty<ServiceSubscriptionDTO>();
            ViewBag.FilterType = "None";
            ViewBag.FilterValue = "Select a student or service to view subscriptions";
        }

        return View(subscriptions);
    }

    // GET: /StudentServiceSubscription/Create?studentId=...&serviceId=...
    public async Task<IActionResult> Create(Guid? studentId, Guid? serviceId)
    {
        var model = new CreateSubscriptionViewModel
        {
            StudentId = studentId ?? Guid.Empty,
            StudentServiceId = serviceId ?? Guid.Empty,
            StartDate = DateTime.Today
        };

        await PopulateViewBags(studentId, serviceId);
        return View(model);
    }

    // POST: /StudentServiceSubscription/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateSubscriptionViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateViewBags(model.StudentId, model.StudentServiceId);
            return View(model);
        }

        try
        {
            var subscribedBy = User.FindFirstValue(ClaimTypes.Name) ?? "system";
            var startDate = DateTime.SpecifyKind(model.StartDate, DateTimeKind.Utc);

            await _mediator.Send(new SubscribeStudentToServiceCommand(
                model.StudentId,
                model.StudentServiceId,
                startDate,
                subscribedBy,
                model.ConditionKey,
                model.SubscriptionLabel,
                model.CustomPrice));

            TempData["SuccessMessage"] = "Subscription created successfully!";
            return RedirectToAction(nameof(Index), new { studentId = model.StudentId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"Error creating subscription: {ex.Message}");
        }

        await PopulateViewBags(model.StudentId, model.StudentServiceId);
        return View(model);
    }

    // GET: /StudentServiceSubscription/Edit/5
    public async Task<IActionResult> Edit(Guid id)
    {
        var subscription = await _mediator.Send(new GetSubscriptionByIdQuery(id));
        if (subscription == null)
        {
            TempData["ErrorMessage"] = "Subscription not found.";
            return RedirectToAction(nameof(Index));
        }

        var model = new UpdateSubscriptionViewModel { CustomPrice = subscription.CustomPrice };

        ViewBag.SubscriptionId = id;
        ViewBag.ServiceName = subscription.ServiceName;
        ViewBag.StudentName = $"{subscription.StudentName} ({subscription.StudentNumber})";
        ViewBag.SubscriptionStatus = subscription.Status;
        ViewBag.IsEditable = subscription.Status == "Active";

        return View(model);
    }

    // POST: /StudentServiceSubscription/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, UpdateSubscriptionViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            await _mediator.Send(new UpdateSubscriptionCustomPriceCommand(id, model.CustomPrice));
            TempData["SuccessMessage"] = "Subscription updated successfully!";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"Error updating subscription: {ex.Message}");
            return View(model);
        }
    }

    // POST: /StudentServiceSubscription/Suspend/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Suspend(Guid id, string? reason, Guid? returnStudentId)
    {
        try
        {
            await _mediator.Send(new SuspendSubscriptionCommand(id, reason));
            TempData["SuccessMessage"] = "Subscription suspended successfully!";
        }
        catch (InvalidOperationException ex) { TempData["ErrorMessage"] = ex.Message; }
        catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; }

        return returnStudentId.HasValue
            ? RedirectToAction(nameof(Index), new { studentId = returnStudentId })
            : RedirectToAction(nameof(Index));
    }

    // POST: /StudentServiceSubscription/Resume/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Resume(Guid id, Guid? returnStudentId)
    {
        try
        {
            await _mediator.Send(new ReinstateSubscriptionCommand(id));
            TempData["SuccessMessage"] = "Subscription reinstated successfully!";
        }
        catch (InvalidOperationException ex) { TempData["ErrorMessage"] = ex.Message; }
        catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; }

        return returnStudentId.HasValue
            ? RedirectToAction(nameof(Index), new { studentId = returnStudentId })
            : RedirectToAction(nameof(Index));
    }

    // POST: /StudentServiceSubscription/Terminate/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Terminate(Guid id, string? reason, Guid? returnStudentId)
    {
        try
        {
            await _mediator.Send(new CancelSubscriptionCommand(id, reason));
            TempData["SuccessMessage"] = "Subscription cancelled successfully!";
        }
        catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; }

        return returnStudentId.HasValue
            ? RedirectToAction(nameof(Index), new { studentId = returnStudentId })
            : RedirectToAction(nameof(Index));
    }

    // POST: /StudentServiceSubscription/BillSingle/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BillSingle(Guid id, Guid? returnStudentId)
    {
        try
        {
            var amount = await _mediator.Send(new BillSubscriptionForTermCommand(id));
            TempData["SuccessMessage"] = $"Subscription billed successfully. Amount: {amount:N2}";
        }
        catch (InvalidOperationException ex) { TempData["ErrorMessage"] = ex.Message; }
        catch (Exception ex) { TempData["ErrorMessage"] = $"Error billing subscription: {ex.Message}"; }

        return returnStudentId.HasValue
            ? RedirectToAction(nameof(Index), new { studentId = returnStudentId })
            : RedirectToAction(nameof(Index));
    }

    // GET: /StudentServiceSubscription/BulkBill
    public async Task<IActionResult> BulkBill(Guid? serviceId)
    {
        var model = new BulkBillViewModel { StudentServiceId = serviceId };
        await PopulateTermAndServiceBags(serviceId);
        return View(model);
    }

    // POST: /StudentServiceSubscription/BulkBill
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkBill(BulkBillViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateTermAndServiceBags(model.StudentServiceId);
            return View(model);
        }

        try
        {
            var result = await _mediator.Send(new BulkBillSubscriptionsForTermCommand(model.AcademicTermId, model.StudentServiceId));
            TempData["SuccessMessage"] = $"Billing complete: {result.TotalBilled} billed, {result.TotalFailed} failed out of {result.TotalProcessed} processed.";

            if (result.Errors.Any())
                TempData["WarningMessage"] = string.Join("; ", result.Errors.Take(5));

            return RedirectToAction(nameof(BulkBill));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"Error during bulk billing: {ex.Message}");
            await PopulateTermAndServiceBags(model.StudentServiceId);
            return View(model);
        }
    }

    // GET: /StudentServiceSubscription/Renew
    public async Task<IActionResult> Renew(Guid? serviceId)
    {
        var model = new RenewSubscriptionsViewModel { StudentServiceId = serviceId };
        await PopulateTermAndServiceBags(serviceId);
        return View(model);
    }

    // POST: /StudentServiceSubscription/Renew
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Renew(RenewSubscriptionsViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateTermAndServiceBags(model.StudentServiceId);
            return View(model);
        }

        try
        {
            var count = await _mediator.Send(new RenewSubscriptionsForTermCommand(model.FromTermId, model.ToTermId, model.StudentServiceId));
            TempData["SuccessMessage"] = $"{count} subscription(s) renewed successfully for the new term.";
            return RedirectToAction(nameof(Renew));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"Error renewing subscriptions: {ex.Message}");
            await PopulateTermAndServiceBags(model.StudentServiceId);
            return View(model);
        }
    }

    // POST: /StudentServiceSubscription/ResetBillingFlags
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetBillingFlags(Guid academicTermId, Guid? studentServiceId)
    {
        try
        {
            var count = await _mediator.Send(new ResetSubscriptionBillingFlagsCommand(academicTermId, studentServiceId));
            TempData["SuccessMessage"] = $"Billing flags reset for {count} subscription(s).";
        }
        catch (Exception ex) { TempData["ErrorMessage"] = $"Error resetting flags: {ex.Message}"; }

        return RedirectToAction(nameof(BulkBill));
    }

    // GET: /StudentServiceSubscription/StudentSummary/5
    public async Task<IActionResult> StudentSummary(Guid studentId)
    {
        var student = await _mediator.Send(new GetStudentQuery(new StudentId(studentId)));
        if (student == null) return NotFound();

        var subscriptions = await _mediator.Send(new GetAllSubscriptionsForStudentQuery(studentId));

        ViewBag.StudentName = $"{student.LastName} {student.FirstName}";
        ViewBag.StudentNumber = student.StudentNumber;
        ViewBag.StudentId = studentId;

        return View(subscriptions);
    }

    // GET: /StudentServiceSubscription/SearchStudents?q=...
    [HttpGet]
    public async Task<IActionResult> SearchStudents(string q)
    {
        if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
            return Json(Array.Empty<object>());

        var students = await _mediator.Send(new GetStudentListQuery(ActiveOnly: true));
        var term = q.Trim().ToLowerInvariant();
        var results = students
            .Where(s =>
                s.FirstName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                s.LastName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                s.StudentNumber.Contains(term, StringComparison.OrdinalIgnoreCase))
            .Take(10)
            .Select(s => new
            {
                id = s.ID,
                name = $"{s.LastName} {s.FirstName}",
                studentNumber = s.StudentNumber
            });
        return Json(results);
    }

    // ─── Helpers ──────────────────────────────────────────────────────────────

    private async Task PopulateViewBags(Guid? selectedStudentId = null, Guid? selectedServiceId = null)
    {
        var services = await _mediator.Send(new GetServiceCatalogueQuery());

        ViewBag.Services = services.Select(s => new SelectListItem
        {
            Value = s.Id.ToString(),
            Text = $"{s.Name} - {s.BasePrice:N2} ({s.Category})",
            Selected = selectedServiceId.HasValue && s.Id == selectedServiceId.Value
        }).ToList();

        // For JS service preview in Create view
        ViewBag.ServicesData = services.ToDictionary(
            s => s.Id.ToString(),
            s => new { s.Name, s.BasePrice, s.Category, s.BillingFrequency });
    }

    private async Task PopulateTermAndServiceBags(Guid? selectedServiceId = null)
    {
        var services = await _mediator.Send(new GetServiceCatalogueQuery());
        var terms = await _mediator.Send(new GetAllAcademicTermsQuery());

        ViewBag.Services = services.Select(s => new SelectListItem
        {
            Value = s.Id.ToString(),
            Text = $"{s.Name} ({s.Category})",
            Selected = selectedServiceId.HasValue && s.Id == selectedServiceId.Value
        }).ToList();

        ViewBag.Terms = terms.OrderByDescending(t => t.StartDate).Select(t => new SelectListItem
        {
            Value = t.Id.ToString(),
            Text = t.TermFullName,
            Selected = t.CurrentTerm
        }).ToList();
    }
}
