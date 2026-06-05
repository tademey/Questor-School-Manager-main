using FeeManagerApplication.AcademicPeriod.Commands.CreateAcademicTerm;
using FeeManagerApplication.AcademicPeriod.Commands.CreateAcademicYear;
using FeeManagerApplication.AcademicPeriod.Commands.UpdateAcademicTermDates;
using FeeManagerApplication.AcademicPeriod.Commands.UpdateAcademicYear;
using FeeManagerApplication.AcademicPeriod.DTOs;
using FeeManagerApplication.AcademicPeriod.Queries.GetAcademicTermById;
using FeeManagerApplication.AcademicPeriod.Queries.GetAcademicYearById;
using FeeManagerApplication.AcademicPeriod.Queries.GetAvailableTermNumbers;
using FeeManagerApplication.AcademicPeriod.Queries.GetCurrentAcademicTerm;
using FeeManagerApplication.AcademicPeriod.Queries.GetCurrentAcademicYear;
using FeeManagerApplication.AcademicPeriod.Queries.GetTermsByYearId;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeeManagerWeb.Controllers
{
    [Authorize]
    public class AcademicPeriodController : Controller
    {
        private readonly IMediator _mediator;

        public AcademicPeriodController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Index()
        {
            var currentYear = await _mediator.Send(new GetCurrentAcademicYearQuery());
            var currentTerm = await _mediator.Send(new GetCurrentAcademicTermQuery());

            IReadOnlyList<AcademicTermDTO> currentYearTerms = new List<AcademicTermDTO>();
            if (currentYear != null)
                currentYearTerms = await _mediator.Send(new GetTermsByYearIdQuery(currentYear.Id));

            ViewBag.CurrentYear = currentYear;
            ViewBag.CurrentTerm = currentTerm;
            ViewBag.CurrentYearTerms = currentYearTerms;

            return View();
        }

        [HttpGet]
        public IActionResult CreateYear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateYear(NewYearDTO model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                await _mediator.Send(new CreateAcademicYearCommand(model.YearName, model.StartDate, model.EndDate));
                TempData["SuccessMessage"] = "Academic year created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> CreateTerm()
        {
            var currentYear = await _mediator.Send(new GetCurrentAcademicYearQuery());
            if (currentYear == null)
            {
                TempData["ErrorMessage"] = "You must create an academic year first before creating a term.";
                return RedirectToAction(nameof(Index));
            }

            var availableTermNumbers = await _mediator.Send(new GetAvailableTermNumbersQuery());
            if (availableTermNumbers.Count == 0)
            {
                TempData["ErrorMessage"] = "Maximum number of terms (3) reached for this academic year. Please create a new academic year.";
                return RedirectToAction(nameof(Index));
            }

            var model = new NewTermDTO { TermNumber = availableTermNumbers.First() };

            ViewBag.CurrentYear = currentYear;
            ViewBag.AvailableTermNumbers = availableTermNumbers;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTerm(NewTermDTO model)
        {
            if (!ModelState.IsValid)
            {
                await RepopulateCreateTermViewBag();
                return View(model);
            }

            try
            {
                await _mediator.Send(new CreateAcademicTermCommand(model.TermNumber, model.StartDate, model.EndDate));
                TempData["SuccessMessage"] = "Academic term created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await RepopulateCreateTermViewBag();
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditYear(Guid id)
        {
            var year = await _mediator.Send(new GetAcademicYearByIdQuery(id));
            if (year == null)
            {
                TempData["ErrorMessage"] = "Academic year not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(year);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditYear(Guid id, AcademicYearDTO model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                await _mediator.Send(new UpdateAcademicYearCommand(id, model.YearName, model.StartDate, model.EndDate));
                TempData["SuccessMessage"] = "Academic year updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditTerm(Guid id)
        {
            var term = await _mediator.Send(new GetAcademicTermByIdQuery(id));
            if (term == null)
            {
                TempData["ErrorMessage"] = "Academic term not found.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.TermName = term.TermFullName;
            ViewBag.AcademicYear = term.YearName;

            return View(term);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTerm(Guid id, AcademicTermDTO model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.TermName = model.TermFullName;
                ViewBag.AcademicYear = model.YearName;
                return View(model);
            }

            try
            {
                await _mediator.Send(new UpdateAcademicTermDatesCommand(id, model.StartDate, model.EndDate));
                TempData["SuccessMessage"] = "Academic term dates updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.TermName = model.TermFullName;
                ViewBag.AcademicYear = model.YearName;
                return View(model);
            }
        }

        private async Task RepopulateCreateTermViewBag()
        {
            ViewBag.CurrentYear = await _mediator.Send(new GetCurrentAcademicYearQuery());
            ViewBag.AvailableTermNumbers = await _mediator.Send(new GetAvailableTermNumbersQuery());
        }
    }
}
