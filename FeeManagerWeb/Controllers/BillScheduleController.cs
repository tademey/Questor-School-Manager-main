using FeeManagerApplication.AcademicPeriod.DTOs;
using FeeManagerApplication.AcademicPeriod.Queries.GetAllAcademicTerms;
using FeeManagerApplication.AcademicPeriod.Queries.GetCurrentAcademicTerm;
using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using FeeManagerApplication.Finance.Commands.CreateBillSchedule;
using FeeManagerApplication.Finance.Commands.DeleteBillSchedule;
using FeeManagerApplication.Finance.Commands.UpdateBillSchedule;
using FeeManagerApplication.Finance.Queries.GetAllBillItems;
using FeeManagerApplication.Finance.Queries.GetAllBillSchedules;
using FeeManagerApplication.Finance.Queries.GetBillScheduleById;
using FeeManagerApplication.Grades.DTOs;
using FeeManagerApplication.Grades.Queries.GetAllGrades;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FeeManagerWeb.Controllers
{
    public class BillScheduleController : Controller
    {
        private readonly IMediator _mediator;

        public BillScheduleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: BillSchedule
        public async Task<IActionResult> Index(BillScheduleFilterViewModel? filter)
        {
            try
            {
                IEnumerable<BillScheduleDTO> billSchedules = await _mediator.Send(new GetAllBillSchedulesQuery());
                
                if (filter == null)
                    filter = new BillScheduleFilterViewModel();
                
                if (!filter.AcademicTermId.HasValue)
                {
                    var currentTerm = await _mediator.Send(new GetCurrentAcademicTermQuery());
                    if (currentTerm != null)
                        filter.AcademicTermId = currentTerm.Id;
                }
                
                if (filter.BillItemId.HasValue)
                    billSchedules = billSchedules.Where(s => s.BillItemId == filter.BillItemId.Value);
                
                if (filter.GradeId.HasValue)
                    billSchedules = billSchedules.Where(s => s.GradeId == filter.GradeId.Value);
                
                if (filter.AcademicTermId.HasValue)
                    billSchedules = billSchedules.Where(s => s.AcademicTermId == filter.AcademicTermId.Value);
                    
                if (!string.IsNullOrEmpty(filter.SearchTerm))
                    billSchedules = billSchedules.Where(s => 
                        (s.BillName != null && s.BillName.Contains(filter.SearchTerm, StringComparison.OrdinalIgnoreCase)) ||
                        (s.BillCode != null && s.BillCode.Contains(filter.SearchTerm, StringComparison.OrdinalIgnoreCase)) ||
                        (s.Description != null && s.Description.Contains(filter.SearchTerm, StringComparison.OrdinalIgnoreCase)));

                await PopulateFilterDropdownsAsync();
                ViewBag.Filter = filter;
                
                if (TempData["SuccessMessage"] != null)
                    ViewBag.SuccessMessage = TempData["SuccessMessage"];
                if (TempData["ErrorMessage"] != null)
                    ViewBag.ErrorMessage = TempData["ErrorMessage"];

                return View(billSchedules.ToList());
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error loading bill schedules: {ex.Message}";
                return View(new List<BillScheduleDTO>());
            }
        }

        // GET: BillSchedule/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            try
            {
                var billSchedule = await _mediator.Send(new GetBillScheduleByIdQuery(id));
                if (billSchedule == null)
                {
                    TempData["ErrorMessage"] = "Bill schedule not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(billSchedule);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading bill schedule: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: BillSchedule/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            try
            {
                var billSchedule = await _mediator.Send(new GetBillScheduleByIdQuery(id));
                if (billSchedule == null)
                {
                    TempData["ErrorMessage"] = "Bill schedule not found.";
                    return RedirectToAction(nameof(Index));
                }

                var editDto = new UpdateBillScheduleDTO
                {
                    Id = id,
                    BillItemId = billSchedule.BillItemId,
                    GradeId = billSchedule.GradeId,
                    Amount = billSchedule.Amount,
                    AcademicTermId = billSchedule.AcademicTermId,
                    Description = billSchedule.Description
                };

                ViewBag.BillItemName = billSchedule.BillName;
                ViewBag.GradeName = billSchedule.GradeName ?? "All Grades";
                ViewBag.AcademicTermName = billSchedule.AcademicTermName;

                await PopulateDropdownsAsync();
                return View(editDto);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading bill schedule: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: BillSchedule/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, UpdateBillScheduleDTO updateDto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(updateDto);
            }

            try
            {
                await _mediator.Send(new UpdateBillScheduleCommand(
                    updateDto.Id, updateDto.BillItemId, updateDto.GradeId,
                    updateDto.Amount, updateDto.AcademicTermId, updateDto.Description));
                TempData["SuccessMessage"] = "Bill schedule updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await PopulateDropdownsAsync();
                return View(updateDto);
            }
        }

        // GET: BillSchedule/Delete/5
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var billSchedule = await _mediator.Send(new GetBillScheduleByIdQuery(id));
                if (billSchedule == null)
                {
                    TempData["ErrorMessage"] = "Bill schedule not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(billSchedule);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading bill schedule: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: BillSchedule/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            try
            {
                await _mediator.Send(new DeleteBillScheduleCommand(id));
                TempData["SuccessMessage"] = "Bill schedule deleted successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting bill schedule: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: BillSchedule/Dashboard
        public async Task<IActionResult> Dashboard(Guid? selectedTermId)
        {
            try
            {
                var billSchedules = await _mediator.Send(new GetAllBillSchedulesQuery());
                var billItems = await _mediator.Send(new GetAllBillItemsQuery());
                var grades = await _mediator.Send(new GetAllGradesQuery());
                var allTerms = await _mediator.Send(new GetAllAcademicTermsQuery());

                var latestTerms = allTerms
                    .Where(t => !string.IsNullOrEmpty(t.YearName))
                    .OrderByDescending(t => t.YearName)
                    .ThenByDescending(t => t.TermNumber)
                    .Take(6)
                    .ToList();

                if (!selectedTermId.HasValue && latestTerms.Any())
                {
                    var currentTerm = await _mediator.Send(new GetCurrentAcademicTermQuery());
                    selectedTermId = currentTerm?.Id ?? latestTerms.First().Id;
                }

                var filteredSchedules = selectedTermId.HasValue
                    ? billSchedules.Where(s => s.AcademicTermId == selectedTermId.Value).ToList()
                    : billSchedules.ToList();

                var selectedTerm = latestTerms.FirstOrDefault(t => t.Id == selectedTermId);
                var selectedTermName = selectedTerm != null
                    ? $"{selectedTerm.YearName} - {selectedTerm.TermName}"
                    : "All Terms";

                var dashboardModel = new BillScheduleDashboardViewModel
                {
                    TotalSchedules = filteredSchedules.Count(),
                    ActiveSchedules = filteredSchedules.Count(),
                    InactiveSchedules = 0,
                    OverdueSchedules = 0,
                    TotalAmount = filteredSchedules.Sum(s => s.Amount),
                    SelectedTermId = selectedTermId,
                    SelectedTermName = selectedTermName,
                    AvailableTerms = latestTerms.Select(t => new TermOption
                    {
                        TermId = t.Id,
                        TermName = $"{t.YearName} - {t.TermName}"
                    }).ToList(),
                    SchedulesByGrade = filteredSchedules.GroupBy(s => s.GradeId != Guid.Empty ? $"Grade {s.GradeId}" : "All Grades")
                        .Select(g => new GradeScheduleSummary
                        {
                            GradeName = g.Key,
                            ScheduleCount = g.Count(),
                            TotalAmount = g.Sum(s => s.Amount)
                        }).ToList(),
                    SchedulesByBillItem = filteredSchedules.GroupBy(s => s.BillName ?? "Unknown")
                        .Select(g => new BillItemScheduleSummary
                        {
                            BillItemName = g.Key,
                            ScheduleCount = g.Count(),
                            TotalAmount = g.Sum(s => s.Amount)
                        }).ToList(),
                    RecentSchedules = filteredSchedules.OrderByDescending(s => s.Id).Take(5).ToList()
                };

                return View(dashboardModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading dashboard: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task PopulateFilterDropdownsAsync()
        {
            var billItems = await _mediator.Send(new GetAllBillItemsQuery());
            var grades = await _mediator.Send(new GetAllGradesQuery());
            var academicTerms = await _mediator.Send(new GetAllAcademicTermsQuery());

            ViewBag.FilterBillItems = new SelectList(billItems, "Id", "BillName");
            ViewBag.FilterGrades = new SelectList(grades, "Id", "GradeName");
            ViewBag.FilterAcademicTerms = new SelectList(academicTerms
                .Where(t => !string.IsNullOrEmpty(t.YearName))
                .OrderByDescending(t => t.StartDate)
                .Select(t => new {
                    Value = t.Id,
                    Text = $"{t.YearName} - {t.TermName}"
                }), "Value", "Text");
        }

        private async Task PopulateDropdownsAsync()
        {
            var billItems = await _mediator.Send(new GetAllBillItemsQuery());
            var grades = await _mediator.Send(new GetAllGradesQuery());
            var academicTerms = await _mediator.Send(new GetAllAcademicTermsQuery());

            ViewBag.BillItems = new SelectList(billItems.Select(bi => new { 
                Value = bi.Id, 
                Text = $"{bi.BillCode} - {bi.BillName}" 
            }), "Value", "Text");

            ViewBag.Grades = new SelectList(grades, "Id", "GradeName");
            
            ViewBag.AcademicTerms = new SelectList(academicTerms
                .Where(t => !string.IsNullOrEmpty(t.YearName))
                .OrderByDescending(t => t.StartDate)
                .Select(t => new {
                    Value = t.Id,
                    Text = $"{t.YearName} - {t.TermName}"
                }), "Value", "Text");
        }
    }

    public class BillScheduleMiniViewModel
    {
        public Guid BillItemId { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }

    // Dashboard ViewModels
    public class BillScheduleDashboardViewModel
    {
        public int TotalSchedules { get; set; }
        public int ActiveSchedules { get; set; }
        public int InactiveSchedules { get; set; }
        public int OverdueSchedules { get; set; }
        public decimal TotalAmount { get; set; }
        public Guid? SelectedTermId { get; set; }
        public string SelectedTermName { get; set; } = string.Empty;
        public List<TermOption> AvailableTerms { get; set; } = new();
        public List<TermScheduleSummary> SchedulesByTerm { get; set; } = new();
        public List<GradeScheduleSummary> SchedulesByGrade { get; set; } = new();
        public List<BillItemScheduleSummary> SchedulesByBillItem { get; set; } = new();
        public List<BillScheduleDTO> RecentSchedules { get; set; } = new();
    }

    public class TermOption
    {
        public Guid TermId { get; set; }
        public string TermName { get; set; } = string.Empty;
    }

    public class TermScheduleSummary
    {
        public Guid TermId { get; set; }
        public string TermName { get; set; } = string.Empty;
        public string AcademicYearName { get; set; } = string.Empty;
        public string FullTermName { get; set; } = string.Empty;
        public int ScheduleCount { get; set; }
        public decimal TotalAmount { get; set; }
        public int TermNumber { get; set; }
        public Guid AcademicYearId { get; set; }
    }

    public class GradeScheduleSummary
    {
        public string GradeName { get; set; } = string.Empty;
        public int ScheduleCount { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class BillItemScheduleSummary
    {
        public string BillItemName { get; set; } = string.Empty;
        public int ScheduleCount { get; set; }
        public decimal TotalAmount { get; set; }
    }

    // Filter ViewModel
    public class BillScheduleFilterViewModel
    {
        public Guid? BillItemId { get; set; }
        public Guid? GradeId { get; set; }
        public Guid? AcademicTermId { get; set; }
        public string? SearchTerm { get; set; }
    }
}
