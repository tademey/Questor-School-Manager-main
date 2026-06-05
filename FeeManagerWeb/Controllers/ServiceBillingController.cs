using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FeeManagerApplication.StudentServices.Queries.GetServiceCatalogue;
using FeeManagerApplication.StudentServices.Queries.GetAllSubscriptionsForStudent;
using FeeManagerApplication.Students.Queries.GetStudent;
using FeeManagerDomain.StudentServices;
using FeeManagerDomain.Students;

namespace FeeManagerWeb.Controllers;

[Authorize]
public class ServiceBillingController : Controller
{
    private readonly IMediator _mediator;

    public ServiceBillingController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET: ServiceBilling
    public IActionResult Index()
    {
        return View();
    }

    // GET: ServiceBilling/Generate
    public IActionResult Generate()
    {
        ViewBag.BillingFrequencies = Enum.GetValues<BillingFrequency>()
            .Select(f => new { Value = (int)f, Text = f.ToString() });
        return View();
    }

    // GET: ServiceBilling/Charges/{studentId}
    public async Task<IActionResult> StudentCharges(Guid studentId)
    {
        var student = await _mediator.Send(new GetStudentQuery(new StudentId(studentId)));
        if (student == null) return NotFound();

        var subscriptions = await _mediator.Send(new GetAllSubscriptionsForStudentQuery(new StudentId(studentId)));
        var activeSubscriptions = subscriptions.Where(s => s.Status == "Active").ToList();

        ViewBag.StudentName = $"{student.LastName} {student.FirstName}";
        ViewBag.StudentNumber = student.StudentNumber;
        ViewBag.TotalCharges = activeSubscriptions.Sum(s => s.EffectivePrice);

        return View(activeSubscriptions);
    }

    // GET: ServiceBilling/Catalogue
    public async Task<IActionResult> Catalogue()
    {
        var services = await _mediator.Send(new GetServiceCatalogueQuery());
        return View(services);
    }
}
