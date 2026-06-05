using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using FeeManagerApplication.Finance.Commands.ScheduleFees;
using FeeManagerApplication.Finance.Queries.GetAllBillItems;
using FeeManagerApplication.Grades.Queries.GetAllGrades;
using FeeManagerWeb.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;

namespace FeeManagerWeb.Controllers
{
    public class FeeSchedulerController : Controller
    {
        private readonly IMediator _mediator;
        private readonly ICurrencyService _currencyService;

        public FeeSchedulerController(
            IMediator mediator,
            ICurrencyService currencyService)
        {
            _mediator = mediator;
            _currencyService = currencyService ?? throw new ArgumentNullException(nameof(currencyService));
        }

        // GET: FeeScheduler
        public async Task<IActionResult> Index()
        {
            try
            {
                var model = new BillScheduleFormViewModel();
                
                // Generate or retrieve session ID
                var sessionId = HttpContext.Session.GetString("FeeSchedulerSessionId");
                if (string.IsNullOrEmpty(sessionId))
                {
                    sessionId = Guid.NewGuid().ToString();
                    HttpContext.Session.SetString("FeeSchedulerSessionId", sessionId);
                }
                model.SessionId = sessionId;
                
                await PopulateDropdownsAsync();
                await PopulateGradesAsync();
                
                // Load any existing temp data from session
                LoadTempDataFromSession(model);
                
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading fee scheduler: {ex.Message}";
                return View(new BillScheduleFormViewModel());
            }
        }

        // POST: FeeScheduler/MoveBillItem - Equivalent to VBA btnMove_Click
        [HttpPost]
        public async Task<IActionResult> MoveBillItem(BillScheduleFormViewModel model)
        {
            try
            {
                // Ensure we have a session ID
                if (string.IsNullOrEmpty(model.SessionId))
                {
                    model.SessionId = HttpContext.Session.GetString("FeeSchedulerSessionId") ?? Guid.NewGuid().ToString();
                    HttpContext.Session.SetString("FeeSchedulerSessionId", model.SessionId);
                }

                if (!model.SelectedBillItemId.HasValue || model.Amount <= 0)
                {
                    TempData["ErrorMessage"] = "Please select a bill item and enter a valid amount.";
                    await PopulateDropdownsAsync();
                    await PopulateGradesAsync();
                    LoadTempDataFromSession(model);
                    return View("Index", model);
                }

                // Get bill item details
                var billItems = await _mediator.Send(new GetAllBillItemsQuery());
                var selectedBillItem = billItems.FirstOrDefault(b => b.Id == model.SelectedBillItemId.Value);
                
                if (selectedBillItem == null)
                {
                    TempData["ErrorMessage"] = "Selected bill item not found.";
                    await PopulateDropdownsAsync();
                    await PopulateGradesAsync();
                    LoadTempDataFromSession(model);
                    return View("Index", model);
                }

                // Load existing temp data
                LoadTempDataFromSession(model);

                // Check for duplicates (equivalent to VBA IsDuplicateBillItem)
                if (model.TempScheduleItems.Any(t => t.BillItemId == selectedBillItem.Id))
                {
                    TempData["ErrorMessage"] = "This bill item already exists in the schedule. Cannot add duplicate.";
                    await PopulateDropdownsAsync();
                    await PopulateGradesAsync();
                    return View("Index", model);
                }

                // Add to temporary schedule items (equivalent to VBA temp table insert)
                var scheduleItem = new BillScheduleMiniDTO
                {
                    BillItemId = selectedBillItem.Id,
                    BillCode = selectedBillItem.BillCode,
                    BillName = selectedBillItem.BillName,
                    Amount = model.Amount,
                    Description = selectedBillItem.BillDescription,
                    AllocationPriority = selectedBillItem.AllocationPriority
                };

                model.TempScheduleItems.Add(scheduleItem);

                // Save to session
                SaveTempDataToSession(model);

                // Clear form fields (equivalent to VBA clearing textboxes)
                var clearedModel = new BillScheduleFormViewModel
                {
                    SessionId = model.SessionId,
                    SelectedBillItemId = null,
                    BillCode = string.Empty,
                    BillName = string.Empty,
                    Amount = 0,
                    TempScheduleItems = model.TempScheduleItems, // Keep the temp items
                    SelectedGradeIds = model.SelectedGradeIds // Keep selected grades
                };

                TempData["SuccessMessage"] = "Bill item added to schedule successfully.";
                
                await PopulateDropdownsAsync();
                await PopulateGradesAsync();
                return View("Index", clearedModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error adding bill item: {ex.Message}";
                await PopulateDropdownsAsync();
                await PopulateGradesAsync();
                LoadTempDataFromSession(model);
                return View("Index", model);
            }
        }

        // POST: FeeScheduler/RemoveItem - Remove item from temporary grid
        [HttpPost]
        public async Task<IActionResult> RemoveItem(Guid billItemId, string sessionId)
        {
            try
            {
                // Use session ID from request or session
                if (string.IsNullOrEmpty(sessionId))
                {
                    sessionId = HttpContext.Session.GetString("FeeSchedulerSessionId") ?? Guid.NewGuid().ToString();
                }

                var model = new BillScheduleFormViewModel { SessionId = sessionId };
                LoadTempDataFromSession(model);

                model.TempScheduleItems.RemoveAll(t => t.BillItemId == billItemId);
                SaveTempDataToSession(model);

                TempData["SuccessMessage"] = "Item removed from schedule.";
                
                await PopulateDropdownsAsync();
                await PopulateGradesAsync();
                return View("Index", model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error removing item: {ex.Message}";
                var currentSessionId = HttpContext.Session.GetString("FeeSchedulerSessionId") ?? Guid.NewGuid().ToString();
                var model = new BillScheduleFormViewModel { SessionId = currentSessionId };
                await PopulateDropdownsAsync();
                await PopulateGradesAsync();
                return View("Index", model);
            }
        }

        // POST: FeeScheduler/ScheduleFees - Equivalent to VBA cmdScheduleBills_Click
        [HttpPost]
        public async Task<IActionResult> ScheduleFees(BillScheduleFormViewModel model)
        {
            try
            {
                // Ensure we have a session ID
                if (string.IsNullOrEmpty(model.SessionId))
                {
                    model.SessionId = HttpContext.Session.GetString("FeeSchedulerSessionId") ?? Guid.NewGuid().ToString();
                }
                
                LoadTempDataFromSession(model);

                if (!model.TempScheduleItems.Any())
                {
                    TempData["ErrorMessage"] = "No bill items in schedule. Please add items before scheduling fees.";
                    await PopulateDropdownsAsync();
                    await PopulateGradesAsync();
                    return View("Index", model);
                }

                if (!model.SelectedGradeIds.Any())
                {
                    TempData["ErrorMessage"] = "No grades selected. Please select at least one grade.";
                    await PopulateDropdownsAsync();
                    await PopulateGradesAsync();
                    return View("Index", model);
                }

                // Create ScheduleFeesDTO (equivalent to VBA CreateBillScheduleDTO)
                var scheduleFeesDto = new ScheduleFeesDTO();

                // Add bill schedules from temp items
                foreach (var tempItem in model.TempScheduleItems)
                {
                    scheduleFeesDto.AddBillSchedule(tempItem);
                }

                // Add selected grades
                foreach (var gradeId in model.SelectedGradeIds)
                {
                    scheduleFeesDto.AddGrade(gradeId);
                }

                // Schedule the fees (equivalent to VBA iBSAppService.ScheduleFees)
                await _mediator.Send(new ScheduleFeesCommand(scheduleFeesDto.BillSchedules, scheduleFeesDto.GradeIds));

                // Clear session data (equivalent to VBA Form_Close clearing temp table)
                ClearSessionData(model.SessionId);
                HttpContext.Session.Remove("FeeSchedulerSessionId");

                TempData["SuccessMessage"] = "Fees scheduled successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error scheduling fees: {ex.Message}";
                await PopulateDropdownsAsync();
                await PopulateGradesAsync();
                LoadTempDataFromSession(model);
                return View("Index", model);
            }
        }

        // AJAX endpoint to get bill item details
        [HttpGet]
        public async Task<IActionResult> GetBillItemDetails(Guid billItemId)
        {
            try
            {
                var billItems = await _mediator.Send(new GetAllBillItemsQuery());
                
                var billItem = billItems.FirstOrDefault(b => b.Id == billItemId);
                
                if (billItem == null)
                    return Json(new { success = false, message = "Bill item not found" });

                var result = new
                {
                    success = true,
                    billCode = billItem.BillCode ?? "",
                    billName = billItem.BillName ?? "",
                    description = billItem.BillDescription ?? ""
                };

                return Json(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetBillItemDetails: {ex.Message}");
                return Json(new { success = false, message = ex.Message });
            }
        }

        private async Task PopulateDropdownsAsync()
        {
            var billItems = await _mediator.Send(new GetAllBillItemsQuery());
            
            var dropdownItems = billItems.Select(bi => new {
                Id = bi.Id,
                DisplayName = $"{bi.BillCode} - {bi.BillName}"
            }).ToList();
            
            ViewBag.BillItems = new SelectList(dropdownItems, "Id", "DisplayName");
        }

        private async Task PopulateGradesAsync()
        {
            var grades = await _mediator.Send(new GetAllGradesQuery());
            ViewBag.Grades = grades.Select(g => new SelectListItem
            {
                Value = g.Id.ToString(),
                Text = g.GradeName,
                Selected = false
            }).ToList();
        }

        private void LoadTempDataFromSession(BillScheduleFormViewModel model)
        {
            var sessionKey = $"TempScheduleItems_{model.SessionId}";
            var tempDataJson = HttpContext.Session.GetString(sessionKey);
            
            if (!string.IsNullOrEmpty(tempDataJson))
            {
                var tempItems = JsonSerializer.Deserialize<List<BillScheduleMiniDTO>>(tempDataJson);
                model.TempScheduleItems = tempItems ?? new List<BillScheduleMiniDTO>();
            }
        }

        private void SaveTempDataToSession(BillScheduleFormViewModel model)
        {
            var sessionKey = $"TempScheduleItems_{model.SessionId}";
            var tempDataJson = JsonSerializer.Serialize(model.TempScheduleItems);
            HttpContext.Session.SetString(sessionKey, tempDataJson);
        }

        private void ClearSessionData(string sessionId)
        {
            var sessionKey = $"TempScheduleItems_{sessionId}";
            HttpContext.Session.Remove(sessionKey);
        }
    }
}
