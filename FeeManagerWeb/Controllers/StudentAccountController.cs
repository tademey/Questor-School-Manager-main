using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using FeeManagerApplication.AcademicPeriod.DTOs;
using FeeManagerApplication.AcademicPeriod.Queries.GetAllAcademicTerms;
using FeeManagerApplication.AcademicPeriod.Queries.GetCurrentAcademicTerm;
using FeeManagerApplication.Finance.Commands.ApplyFeeWaiver;
using FeeManagerApplication.Finance.Commands.AssignCustomBill;
using FeeManagerApplication.Finance.Commands.AssignScheduledBillsToGrades;
using FeeManagerApplication.Finance.Commands.CreateBillPaymentLinesForNewTerm;
using FeeManagerApplication.Finance.Commands.MakePayment;
using FeeManagerApplication.Finance.Commands.ProcessRefund;
using FeeManagerApplication.Finance.Commands.RemoveBill;
using FeeManagerApplication.Finance.Commands.RemoveWaiver;
using FeeManagerApplication.Finance.Commands.UpdateBill;
using FeeManagerApplication.Finance.Commands.UpdateWaiver;
using FeeManagerApplication.Finance.DTOs;
using FeeManagerApplication.Finance.Queries.GetBillPaymentLines;
using FeeManagerApplication.Finance.Queries.GetStudentAccount;
using FeeManagerApplication.Finance.Queries.GetStudentAccountsList;
using FeeManagerApplication.Finance.Queries.GetStudentFees;
using FeeManagerApplication.Finance.Queries.GetStudentTransactionStatement;
using FeeManagerApplication.Finance.Queries.GetTotalPaymentsForTerm;
using FeeManagerApplication.Grades.DTOs;
using FeeManagerApplication.Grades.Queries.GetAllGrades;
using FeeManagerApplication.Grades.Queries.GetAllLevels;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Finance.Services;
using FeeManagerDomain.Grades;
using FeeManagerInfrastructure.Data;
using FeeManagerInfrastructure.Tenancy;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using FeeManagerDomain.Identity;
using FeeManagerWeb.Services;

namespace FeeManagerWeb.Controllers
{
    [Authorize]
    public class StudentAccountController : Controller
    {
        private readonly FeeManagerDbContext _context;
        private readonly ITenantContext _tenantContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrencyService _currencyService;
        private readonly IMediator _mediator;

        public StudentAccountController(
            FeeManagerDbContext context,
            ITenantContext tenantContext,
            UserManager<ApplicationUser> userManager,
            ICurrencyService currencyService,
            IMediator mediator)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _currencyService = currencyService ?? throw new ArgumentNullException(nameof(currencyService));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        // GET: StudentAccount
        public async Task<IActionResult> Index(Guid? termId = null, Guid? levelId = null, Guid? gradeId = null, string sortBy = "StudentNumber", string sortOrder = "asc", int page = 1)
        {
            const int pageSize = 50;
            
            try
            {
                if (!termId.HasValue)
                {
                    var currentTerm = await _mediator.Send(new GetCurrentAcademicTermQuery());
                    termId = currentTerm?.Id;
                }

                var allTerms = await _mediator.Send(new GetAllAcademicTermsQuery());
                ViewBag.Terms = allTerms
                    .OrderByDescending(t => t.StartDate)
                    .ThenByDescending(t => t.TermNumber)
                    .Select(t => new SelectListItem
                    {
                        Value = t.Id.ToString(),
                        Text = $"{t.TermName} ({t.YearName})",
                        Selected = t.Id == termId
                    }).ToList();

                var allLevels = await _mediator.Send(new GetAllLevelsQuery());
                ViewBag.Levels = allLevels.Select(l => new SelectListItem
                {
                    Value = l.Id.ToString(),
                    Text = l.LevelName,
                    Selected = l.Id == levelId
                }).ToList();

                var allGrades = await _mediator.Send(new GetAllGradesQuery());
                var filteredGrades = levelId.HasValue
                    ? allGrades.Where(g => g.LevelId == levelId.Value)
                    : allGrades;
                ViewBag.Grades = filteredGrades.Select(g => new SelectListItem
                {
                    Value = g.Id.ToString(),
                    Text = g.GradeName,
                    Selected = g.Id == gradeId
                }).ToList();

                ViewBag.SelectedTermId = termId;
                ViewBag.SelectedTermName = allTerms
                    .OrderByDescending(t => t.StartDate)
                    .ThenByDescending(t => t.TermNumber)
                    .FirstOrDefault(t => t.Id == termId)?.TermName ?? "All Terms";
                ViewBag.SelectedLevelId = levelId;
                ViewBag.SelectedGradeId = gradeId;
                ViewBag.CurrentSortBy = sortBy;
                ViewBag.CurrentSortOrder = sortOrder;

                IEnumerable<StudentAccountDTO> studentAccounts;
                if (termId.HasValue)
                {
                    studentAccounts = await _mediator.Send(new GetStudentAccountsListQuery(ActiveOnly: true));
                    ViewBag.TotalTermPayments = await _mediator.Send(new GetTotalPaymentsForTermQuery(termId.Value));
                }
                else
                {
                    studentAccounts = await _mediator.Send(new GetStudentAccountsListQuery(ActiveOnly: true));
                    ViewBag.TotalTermPayments = null;
                }

                if (levelId.HasValue)
                {
                    studentAccounts = studentAccounts.Where(sa => sa.LevelID == levelId.Value);
                }

                if (gradeId.HasValue)
                {
                    studentAccounts = studentAccounts.Where(sa => sa.GradeID == gradeId.Value);
                }

                // Materialize the filtered results for statistics calculation
                var filteredAccountsList = studentAccounts.ToList();
                
                // Calculate statistics from ALL filtered accounts (before pagination)
                ViewBag.TotalBilledFiltered = filteredAccountsList.Sum(sa => sa.TotalBilled);
                ViewBag.TotalPaidFiltered = filteredAccountsList.Sum(sa => sa.TotalPaid);
                ViewBag.TotalBalanceFiltered = filteredAccountsList.Sum(sa => sa.Balance);
                
                // Get total count for pagination
                var totalCount = filteredAccountsList.Count;
                
                // Apply sorting
                IEnumerable<StudentAccountDTO> sortedAccounts = sortBy switch
                {
                    "StudentNumber" => sortOrder == "asc" 
                        ? filteredAccountsList.OrderBy(sa => sa.StudentNumber) 
                        : filteredAccountsList.OrderByDescending(sa => sa.StudentNumber),
                    "StudentName" => sortOrder == "asc" 
                        ? filteredAccountsList.OrderBy(sa => sa.StudentFullName) 
                        : filteredAccountsList.OrderByDescending(sa => sa.StudentFullName),
                    "TotalBilled" => sortOrder == "asc" 
                        ? filteredAccountsList.OrderBy(sa => sa.TotalBilled) 
                        : filteredAccountsList.OrderByDescending(sa => sa.TotalBilled),
                    "TotalPaid" => sortOrder == "asc" 
                        ? filteredAccountsList.OrderBy(sa => sa.TotalPaid) 
                        : filteredAccountsList.OrderByDescending(sa => sa.TotalPaid),
                    "Balance" => sortOrder == "asc" 
                        ? filteredAccountsList.OrderBy(sa => sa.Balance) 
                        : filteredAccountsList.OrderByDescending(sa => sa.Balance),
                    "RunningBalance" => sortOrder == "asc" 
                        ? filteredAccountsList.OrderBy(sa => sa.RunningBalance) 
                        : filteredAccountsList.OrderByDescending(sa => sa.RunningBalance),
                    _ => sortOrder == "asc" 
                        ? filteredAccountsList.OrderBy(sa => sa.StudentNumber) 
                        : filteredAccountsList.OrderByDescending(sa => sa.StudentNumber)
                };

                // Apply pagination efficiently
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
                var pagedAccounts = sortedAccounts
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                // Pass pagination info to view
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                ViewBag.TotalCount = totalCount;
                ViewBag.PageSize = pageSize;
                ViewBag.HasPreviousPage = page > 1;
                ViewBag.HasNextPage = page < totalPages;

                return View(pagedAccounts);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading student accounts: {ex.Message}";
                ViewBag.CurrentPage = 1;
                ViewBag.TotalPages = 0;
                ViewBag.TotalCount = 0;
                ViewBag.PageSize = pageSize;
                return View(new List<StudentAccountDTO>());
            }
        }

        // GET: StudentAccount/Details/studentNumber
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            try
            {
                var studentAccount = await _mediator.Send(new GetStudentAccountQuery(id));
                if (studentAccount == null)
                {
                    return NotFound();
                }

                var billPaymentLines = await _mediator.Send(new GetBillPaymentLinesQuery(id));
                ViewBag.BillPaymentLines = billPaymentLines;

                var currentTerm = await _mediator.Send(new GetCurrentAcademicTermQuery());
                ViewBag.CurrentTerm = currentTerm;

                if (currentTerm != null && billPaymentLines.Any())
                {
                    var currentTermLine = billPaymentLines.FirstOrDefault(bpl => bpl.TermId == currentTerm.Id);

                    var currentTermBill     = currentTermLine?.TotalBill ?? 0;
                    var currentTermPaid     = currentTermLine?.TotalPaid ?? 0;
                    var currentTermRefunds  = currentTermLine?.TotalRefunds ?? 0;
                    var currentTermWaived   = currentTermLine?.TotalWaived ?? 0;
                    var currentTermCf       = currentTermLine?.CarryForward ?? 0;
                    var netCurrentTermPaid  = currentTermPaid - currentTermRefunds;
                    // EffectiveObligation = net fees + carry forward from previous term(s)
                    var effectiveObligation = currentTermBill + currentTermCf;

                    ViewBag.CurrentTermBill         = currentTermBill;
                    ViewBag.CurrentTermPaid         = currentTermPaid;
                    ViewBag.CurrentTermRefunds      = currentTermRefunds;
                    ViewBag.CurrentTermWaived       = currentTermWaived;
                    ViewBag.CurrentTermCarryForward = currentTermCf;
                    ViewBag.CurrentTermBalance      = currentTermLine?.Balance ?? 0;
                    ViewBag.NetCurrentTermPaid      = netCurrentTermPaid;
                    ViewBag.EffectiveObligation     = effectiveObligation;
                    // Legacy ViewBag keys kept for any remaining usages
                    ViewBag.TotalBillForTerm        = effectiveObligation;
                    ViewBag.PreviousTermsArrears    = currentTermCf > 0 ? currentTermCf : 0;
                }
                else
                {
                    ViewBag.CurrentTermBill         = 0;
                    ViewBag.CurrentTermPaid         = 0;
                    ViewBag.CurrentTermRefunds      = 0;
                    ViewBag.CurrentTermWaived       = 0;
                    ViewBag.CurrentTermCarryForward = 0;
                    ViewBag.CurrentTermBalance      = 0;
                    ViewBag.NetCurrentTermPaid      = 0;
                    ViewBag.EffectiveObligation     = 0;
                    ViewBag.TotalBillForTerm        = 0;
                    ViewBag.PreviousTermsArrears    = 0;
                }

                return View(studentAccount);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading student account details: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: StudentAccount/Fees/studentNumber
        public async Task<IActionResult> Fees(string id, Guid? termId = null)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            try
            {
                var termIdTyped = termId.HasValue ? new AcademicTermId(termId.Value) : (AcademicTermId?)null;
                var studentFees = await _mediator.Send(new GetStudentFeesQuery(id, termIdTyped));
                return View(studentFees);
            }
            catch (InvalidOperationException ex)
            {
                ViewBag.Error = ex.Message;
                return View("Error");
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading student fees: {ex.Message}";
                return View("Error");
            }
        }

        // GET: StudentAccount/MakePayment/studentNumber
        public IActionResult MakePayment()
        {
            var model = new MakePaymentDTO();
            ViewBag.PaymentModes = GetPaymentModes();
            return View(model);
        }

        // POST: StudentAccount/MakePayment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MakePayment(MakePaymentDTO model)
        {
            ViewBag.PaymentModes = GetPaymentModes();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var paymentMode = Enum.Parse<PaymentMode>(model.PaymentMode, ignoreCase: true);
                var result = await _mediator.Send(new MakePaymentCommand(model.StudentNumber, model.Amount, paymentMode));
                TempData["SuccessMessage"] = $"Payment of {model.Amount:C} successfully recorded for student {model.StudentNumber}";
                return RedirectToAction(nameof(Details), new { id = model.StudentNumber });
            }
            catch (InvalidOperationException ex)
            {
                ViewBag.Error = ex.Message;
                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error processing payment: {ex.Message}";
                return View(model);
            }
        }

        // GET: StudentAccount/AssignBillToStudent
        public IActionResult AssignBillToStudent()
        {
            var model = new AssignBillToStudentDTO();
            return View(model);
        }

        // POST: StudentAccount/AssignBillToStudent
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignBillToStudent(AssignBillToStudentDTO model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var student = await _mediator.Send(new GetStudentAccountQuery(model.StudentNumber));
                if (student == null)
                {
                    ViewBag.Error = $"Student with number '{model.StudentNumber}' not found.";
                    return View(model);
                }
                
                if (!student.IsActive)
                {
                    ViewBag.Error = $"Cannot assign bill to inactive student '{model.StudentNumber}'. Reactivate the student first.";
                    return View(model);
                }

                var currentTerm = await _mediator.Send(new GetCurrentAcademicTermQuery());
                if (currentTerm == null)
                    throw new InvalidOperationException("No current academic term found.");

                await _mediator.Send(new AssignCustomBillCommand(
                    StudentNumber: model.StudentNumber,
                    Description: model.BillDescription,
                    Amount: model.Amount,
                    AcademicTermId: currentTerm.Id));
                TempData["SuccessMessage"] = $"Custom bill '{model.BillDescription}' successfully assigned to student {model.StudentNumber}";
                return RedirectToAction(nameof(Details), new { id = model.StudentNumber });
            }
            catch (InvalidOperationException ex)
            {
                ViewBag.Error = ex.Message;
                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error assigning bill: {ex.Message}";
                return View(model);
            }
        }

        // GET: StudentAccount/AssignBillToClass
        public async Task<IActionResult> AssignBillToClass()
        {
            try
            {
                var grades = await _mediator.Send(new GetAllGradesQuery());
                ViewBag.Grades = grades.Select(g => new { g.Id, g.GradeName }).ToList();
                var model = new AssignBillsToClassesDTO();
                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading grades: {ex.Message}";
                return View(new AssignBillsToClassesDTO());
            }
        }

        // POST: StudentAccount/AssignBillToClass
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignBillToClass(AssignBillsToClassesDTO model)
        {
            try
            {
                var grades = await _mediator.Send(new GetAllGradesQuery());
                ViewBag.Grades = grades.Select(g => new { g.Id, g.GradeName }).ToList();

                if (!ModelState.IsValid || !model.GradeIds.Any())
                {
                    if (!model.GradeIds.Any())
                    {
                        ViewBag.Error = "Please select at least one grade.";
                    }
                    return View(model);
                }

                await _mediator.Send(new AssignScheduledBillsToGradesCommand(
                    model.GradeIds, 
                    model.UpdateExistingBills, 
                    model.ForceUpdateAll));
                
                var selectedGrades = grades.Where(g => model.GradeIds.Contains(g.Id)).Select(g => g.GradeName);
                var gradeNames = string.Join(", ", selectedGrades);
                TempData["SuccessMessage"] = $"Scheduled bills successfully assigned to all students in: {gradeNames}";
                
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ViewBag.Error = ex.Message;
                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error assigning bills to classes: {ex.Message}";
                return View(model);
            }
        }

        // AJAX: Get student details by student number
        [HttpGet]
        public async Task<IActionResult> GetStudentByNumber(string studentNumber)
        {
            if (string.IsNullOrEmpty(studentNumber))
            {
                return Json(new { success = false, message = "Student number is required" });
            }

            try
            {
                var student = await _mediator.Send(new GetStudentAccountQuery(studentNumber));
                if (student == null)
                {
                    return Json(new { success = false, message = "Student not found" });
                }

                return Json(new { 
                    success = true, 
                    studentName = student.StudentFullName,
                    gradeName = student.GradeName
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // DELETE: Remove bill from student
        [HttpPost]
        public async Task<IActionResult> RemoveBill(Guid billId, string studentNumber)
        {
            try
            {
                await _mediator.Send(new RemoveBillCommand(studentNumber, billId));
                TempData["SuccessMessage"] = "Bill removed successfully";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error removing bill: {ex.Message}";
            }

            return RedirectToAction("Fees", new { id = studentNumber });
        }

        // GET: Edit student bill
        [HttpGet]
        public async Task<IActionResult> EditBill(Guid billId, string studentNumber)
        {
            try
            {
                var billPaymentLines = await _mediator.Send(new GetBillPaymentLinesQuery(studentNumber));
                var bplWithBill = billPaymentLines.FirstOrDefault(bpl => bpl.Bills.Any(b => b.Id == billId));
                var bill = bplWithBill?.Bills.FirstOrDefault(b => b.Id == billId);
                if (bill == null)
                {
                    TempData["ErrorMessage"] = "Bill not found";
                    return RedirectToAction("Fees", new { id = studentNumber });
                }

                // Guard: service subscription bills cannot be edited directly
                if (bill.ServiceSubscriptionId != null)
                {
                    TempData["ErrorMessage"] = "Service subscription bills cannot be edited directly. Manage them through the subscription."
                        + " You can delete this bill after suspending or terminating the subscription.";
                    return RedirectToAction("Fees", new { id = studentNumber });
                }

                var model = new EditBillDTO
                {
                    BillId = billId,
                    BillPaymentLineId = bplWithBill!.Id,
                    StudentNumber = studentNumber,
                    Description = bill.Description,
                    Amount = bill.Amount,
                    ServiceSubscriptionId = bill.ServiceSubscriptionId,
                    Waivers = bill.FeeWaivers
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading bill: {ex.Message}";
                return RedirectToAction("Fees", new { id = studentNumber });
            }
        }

        // POST: Edit student bill
        [HttpPost]
        public async Task<IActionResult> EditBill(EditBillDTO model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _mediator.Send(new UpdateBillCommand(model.StudentNumber, model.BillId, model.Description, model.Amount));
                TempData["SuccessMessage"] = "Bill updated successfully";
                return RedirectToAction("Fees", new { id = model.StudentNumber });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error updating bill: {ex.Message}";
                return View(model);
            }
        }

        // POST: Remove a fee waiver from a bill
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveWaiver(Guid billId, Guid waiverId, Guid bplId, string studentNumber)
        {
            try
            {
                await _mediator.Send(new RemoveWaiverCommand(
                    studentNumber,
                    new BillPaymentLineId(bplId),
                    new BillId(billId),
                    new FeeWaiverId(waiverId)));
                TempData["SuccessMessage"] = "Waiver removed successfully";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error removing waiver: {ex.Message}";
            }

            return RedirectToAction("EditBill", new { billId, studentNumber });
        }

        // POST: Update a fee waiver on a bill
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateWaiver(UpdateWaiverDTO model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid waiver data. Please check your inputs.";
                return RedirectToAction("EditBill", new { billId = model.BillId, studentNumber = model.StudentNumber });
            }

            try
            {
                await _mediator.Send(new UpdateWaiverCommand(
                    model.StudentNumber,
                    new BillPaymentLineId(model.BillPaymentLineId),
                    new BillId(model.BillId),
                    new FeeWaiverId(model.WaiverId),
                    model.WaiverType,
                    model.WaiverBasis,
                    model.Reason,
                    model.FixedAmount,
                    model.Percentage));
                TempData["SuccessMessage"] = "Waiver updated successfully";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error updating waiver: {ex.Message}";
            }

            return RedirectToAction("EditBill", new { billId = model.BillId, studentNumber = model.StudentNumber });
        }

        // GET: StudentAccount/Refund/studentNumber
        public async Task<IActionResult> Refund(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            try
            {
                var studentAccount = await _mediator.Send(new GetStudentAccountQuery(id));
                if (studentAccount == null)
                {
                    return NotFound();
                }

                var model = new ProcessRefundDTO
                {
                    StudentNumber = id,
                    StudentName = studentAccount.StudentFullName,
                    Description = "Refund of credit balance to student"
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading refund form: {ex.Message}";
                return RedirectToAction("Details", new { id });
            }
        }

        // POST: StudentAccount/Refund
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Refund(ProcessRefundDTO model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _mediator.Send(new ProcessRefundCommand(model.StudentNumber, model.Amount, model.Description));
                TempData["SuccessMessage"] = $"Refund of {model.Amount:C} processed successfully for {model.StudentNumber}";
                return RedirectToAction("Details", new { id = model.StudentNumber });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error processing refund: {ex.Message}";
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        // AJAX: Get student by number for refund form
        [HttpGet]
        public async Task<IActionResult> GetStudentByNumberForRefund(string studentNumber)
        {
            try
            {
                var studentAccount = await _mediator.Send(new GetStudentAccountQuery(studentNumber));
                if (studentAccount == null)
                {
                    return Json(new { success = false, message = "Student not found" });
                }

                return Json(new
                {
                    success = true,
                    studentName = studentAccount.StudentFullName,
                    currentBalance = studentAccount.Balance
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBillPaymentLinesForCurrentTerm()
        {
            // TODO: leave this method as is for now and similar so admin can access them. BPL cant be directly manipulated from here.
            try
            {
                var currentTerm = await _mediator.Send(new GetCurrentAcademicTermQuery());
                if (currentTerm == null)
                {
                    TempData["ErrorMessage"] = "No current academic term found. Cannot create bill payment lines.";
                    return RedirectToAction("BillPaymentLines");
                }

                await _mediator.Send(new CreateBillPaymentLinesForNewTermCommand(currentTerm.Id));
                TempData["SuccessMessage"] = $"Bill payment lines created successfully for all active students in term: {currentTerm.TermName}";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error creating bill payment lines: {ex.Message}";
            }

            return RedirectToAction("BillPaymentLines");
        }

        [HttpGet]
        public async Task<IActionResult> BillPaymentLines()
        {
            try
            {
                var allAccounts = await _mediator.Send(new GetStudentAccountsListQuery(ActiveOnly: true));
                return View(allAccounts);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading bill payment lines: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // GET: StudentAccount/PrintBill/studentNumber
        public async Task<IActionResult> PrintBill(string id, Guid? termId = null)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            try
            {
                var termIdTyped = termId.HasValue ? new AcademicTermId(termId.Value) : (AcademicTermId?)null;
                var studentFees = await _mediator.Send(new GetStudentFeesQuery(id, termIdTyped));
                
                // Get tenant school information
                var currentTenantId = _tenantContext.CurrentTenantId;
                if (currentTenantId.HasValue)
                {
                    var tenant = await _context.Tenants
                        .FirstOrDefaultAsync(t => t.Id == currentTenantId.Value);

                    if (tenant != null)
                    {
                        // Use tenant school information with proper fallbacks
                        ViewBag.SchoolName = !string.IsNullOrEmpty(tenant.SchoolName) ? tenant.SchoolName : tenant.Name;
                        ViewBag.SchoolAddress = !string.IsNullOrEmpty(tenant.Address) 
                            ? $"{tenant.Address}{(!string.IsNullOrEmpty(tenant.City) ? $", {tenant.City}" : "")}{(!string.IsNullOrEmpty(tenant.State) ? $", {tenant.State}" : "")}" 
                            : "School Address";
                        ViewBag.SchoolPhone = !string.IsNullOrEmpty(tenant.Phone) ? tenant.Phone : "Phone Number";
                        ViewBag.SchoolEmail = !string.IsNullOrEmpty(tenant.Email) ? tenant.Email : tenant.ContactEmail;
                    }
                    else
                    {
                        // Fallback if tenant not found
                        ViewBag.SchoolName = "School Name";
                        ViewBag.SchoolAddress = "School Address";
                        ViewBag.SchoolPhone = "Phone Number";
                        ViewBag.SchoolEmail = "school@email.com";
                    }
                }
                else
                {
                    // Fallback if no tenant context
                    ViewBag.SchoolName = "School Name";
                    ViewBag.SchoolAddress = "School Address";
                    ViewBag.SchoolPhone = "Phone Number";
                    ViewBag.SchoolEmail = "school@email.com";
                }
                
                ViewBag.PrintDate = DateTime.Now;
                
                // Get current user's full name
                var currentUser = await _userManager.GetUserAsync(User);
                ViewBag.IssuedBy = currentUser?.FullName ?? User?.Identity?.Name ?? "System";
                
                return View(studentFees);
            }
            catch (InvalidOperationException ex)
            {
                ViewBag.Error = ex.Message;
                return View("Error");
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading student bill: {ex.Message}";
                return View("Error");
            }
        }

        // GET: StudentAccount/PrintTransactions/studentNumber
        public async Task<IActionResult> PrintTransactions(string id, Guid? termId = null, bool allTerms = false)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            try
            {
                var statement = await _mediator.Send(
                    new GetStudentTransactionStatementQuery(id, termId, allTerms));

                if (statement == null) return NotFound();

                // Enrich with tenant school info not available in Application layer
                var currentTenantId = _tenantContext.CurrentTenantId;
                if (currentTenantId.HasValue)
                {
                    var tenant = await _context.Tenants
                        .FirstOrDefaultAsync(t => t.Id == currentTenantId.Value);
                    if (tenant != null)
                    {
                        statement.SchoolName = !string.IsNullOrEmpty(tenant.SchoolName) ? tenant.SchoolName : tenant.Name;
                        statement.SchoolAddress = !string.IsNullOrEmpty(tenant.Address)
                            ? $"{tenant.Address}{(!string.IsNullOrEmpty(tenant.City) ? $", {tenant.City}" : "")}{(!string.IsNullOrEmpty(tenant.State) ? $", {tenant.State}" : "")}"
                            : string.Empty;
                        statement.SchoolPhone = tenant.Phone ?? string.Empty;
                        statement.SchoolEmail = !string.IsNullOrEmpty(tenant.Email) ? tenant.Email : (tenant.ContactEmail ?? string.Empty);
                    }
                }

                var currentUser = await _userManager.GetUserAsync(User);
                statement.IssuedBy = currentUser?.FullName ?? User?.Identity?.Name ?? "System";

                return View(statement);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading transaction statement: {ex.Message}";
                return View("Error");
            }
        }

        // GET: StudentAccount/ExportBillCsv?id=studentNumber&termId=guid
        public async Task<IActionResult> ExportBillCsv(string id, Guid? termId = null)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var termIdTyped = termId.HasValue ? new AcademicTermId(termId.Value) : (AcademicTermId?)null;
            var fees = await _mediator.Send(new GetStudentFeesQuery(id, termIdTyped));
            if (fees == null) return NotFound();

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Description,Amount,Waived Amount,Date Assigned,Term");
            foreach (var bill in fees.CurrentTermFees)
            {
                sb.AppendLine($"\"{EscapeCsv(bill.Description)}\",{bill.Amount:F2},{bill.WaivedAmount:F2},{bill.DateAssigned:yyyy-MM-dd},{EscapeCsv(bill.TermName)}");
            }

            var bytes = System.Text.Encoding.UTF8.GetBytes(sb.ToString());
            var filename = $"bill_{id}_{(termId.HasValue ? termId.Value.ToString("N")[..8] : "all")}_{DateTime.UtcNow:yyyyMMdd}.csv";
            return File(bytes, "text/csv", filename);
        }

        // GET: StudentAccount/ExportTransactionsCsv?id=studentNumber&termId=guid&allTerms=false
        public async Task<IActionResult> ExportTransactionsCsv(string id, Guid? termId = null, bool allTerms = false)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var statement = await _mediator.Send(new GetStudentTransactionStatementQuery(id, termId, allTerms));
            if (statement == null) return NotFound();

            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Transaction Statement — {EscapeCsv(statement.TermName)}");
            sb.AppendLine($"Student,{EscapeCsv(statement.StudentFullName)} ({EscapeCsv(statement.StudentNumber)})");
            sb.AppendLine($"Grade,{EscapeCsv(statement.GradeName)}");
            sb.AppendLine($"Opening Balance,{statement.OpeningBalance:F2}");
            sb.AppendLine();
            sb.AppendLine("Date,Type,Narration,Debit,Credit,Balance,Payment Mode");
            foreach (var line in statement.Transactions)
            {
                sb.AppendLine($"{line.Date:yyyy-MM-dd},{EscapeCsv(line.TransactionType)},{EscapeCsv(line.Narration)},{line.DebitAmount:F2},{line.CreditAmount:F2},{line.RunningBalance:F2},{EscapeCsv(line.PaymentMode ?? "")}");
            }
            sb.AppendLine($"Closing Balance,{statement.ClosingBalance:F2}");

            var bytes = System.Text.Encoding.UTF8.GetBytes(sb.ToString());
            var filename = $"transactions_{id}_{(termId.HasValue ? termId.Value.ToString("N")[..8] : "all")}_{DateTime.UtcNow:yyyyMMdd}.csv";
            return File(bytes, "text/csv", filename);
        }

        private static string EscapeCsv(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
                return $"\"{value.Replace("\"", "\"\"")}\"";
            return value;
        }

        // GET: StudentAccount/PrintReceipt/{paymentId}
        public async Task<IActionResult> PrintReceipt(string paymentReference)
        {
            try
            {
                var payment = await _context.Payments
                    .Include(p => p.BillPaymentLine!)
                        .ThenInclude(bpl => bpl.Bills)
                    .FirstOrDefaultAsync(p => p.Reference == paymentReference);
                if (payment == null)
                {
                    TempData["ErrorMessage"] = "Payment not found";
                    return RedirectToAction("Index");
                }

                // Get tenant school information
                var tenantId = _tenantContext.CurrentTenantId;
                if (tenantId.HasValue)
                {
                    var tenant = await _context.Tenants.FindAsync(tenantId.Value);
                    if (tenant != null)
                    {
                        ViewBag.SchoolName = tenant.SchoolName ?? tenant.Name;
                        ViewBag.SchoolAddress = tenant.Address;
                        ViewBag.SchoolCity = tenant.City;
                        ViewBag.SchoolState = tenant.State;
                        ViewBag.SchoolCountry = tenant.Country;
                        ViewBag.SchoolPhone = tenant.Phone;
                        ViewBag.SchoolEmail = tenant.Email ?? tenant.ContactEmail;
                        ViewBag.SchoolWebsite = tenant.Website;
                        ViewBag.SchoolLogoUrl = tenant.LogoUrl;
                    }
                }

                // Load StudentAccount separately (separate aggregate root)
                if (payment.BillPaymentLine != null)
                {
                    var studentAccount = await _context.StudentAccounts
                        .Include(sa => sa.Student!)
                            .ThenInclude(s => s.Grade)
                        .FirstOrDefaultAsync(sa => sa.Id == payment.BillPaymentLine.StudentAccountId);

                    if (studentAccount != null)
                    {
                        ViewBag.Balance = studentAccount.Balance.Amount;
                        if (studentAccount.Student != null)
                        {
                            ViewBag.StudentFullName = $"{studentAccount.Student.Name?.FirstName} {studentAccount.Student.Name?.LastName}".Trim();
                            ViewBag.StudentNumber = studentAccount.Student.StudentNumber?.Value;
                            ViewBag.GradeName = studentAccount.Student.Grade?.GradeName;
                            ViewBag.AdmissionNumber = studentAccount.Student.AdmissionNumber?.Value;
                        }
                    }
                    else
                    {
                        ViewBag.Balance = 0m;
                    }

                    // Load AcademicTerm separately
                    var term = await _context.AcademicTerms
                        .FirstOrDefaultAsync(t => t.Id == payment.BillPaymentLine.TermId);
                    ViewBag.TermFullName = term?.TermFullName;

                    // Set payment description based on bills
                    if (payment.BillPaymentLine.Bills?.Any() == true)
                    {
                        var billDescriptions = payment.BillPaymentLine.Bills.Select(b => b.Description).Distinct();
                        ViewBag.PaymentDescription = string.Join(", ", billDescriptions);
                    }
                    else
                    {
                        ViewBag.PaymentDescription = "School Fees";
                    }
                }
                else
                {
                    ViewBag.Balance = 0m;
                    ViewBag.PaymentDescription = "School Fees";
                }

                return View(payment);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading payment receipt: {ex.Message}";
                return View("Error");
            }
        }

        private static List<SelectListItem> GetPaymentModes()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "Cash", Text = "Cash", Selected = true },
                new SelectListItem { Value = "Card", Text = "Card" },
                new SelectListItem { Value = "BankTransfer", Text = "Bank Transfer" },
                new SelectListItem { Value = "Cheque", Text = "Cheque" },
                new SelectListItem { Value = "MobileMoney_MTN", Text = "Mobile Money (MTN)" },
                new SelectListItem { Value = "MobileMoney_Vodafone", Text = "Mobile Money (Vodafone)" },
                new SelectListItem { Value = "MobileMoney_AirtelTigo", Text = "Mobile Money (AirtelTigo)" },
                new SelectListItem { Value = "GovernmentGrant", Text = "Government Grant" },
                new SelectListItem { Value = "InternalTransfer", Text = "Internal Transfer" },
                new SelectListItem { Value = "Other", Text = "Other" }
            };
        }

        // POST: StudentAccount/ApplyFeeWaiver
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyFeeWaiver(ApplyFeeWaiverDTO model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Invalid input. Please check the form data." });
            }

            try
            {
                if ((model.Percentage.HasValue && model.Amount.HasValue) ||
                    (!model.Percentage.HasValue && !model.Amount.HasValue))
                {
                    return Json(new { success = false, message = "Please specify either a percentage or a fixed amount, not both." });
                }

                if (model.Percentage.HasValue && (model.Percentage < 0 || model.Percentage > 100))
                {
                    return Json(new { success = false, message = "Percentage must be between 0 and 100." });
                }

                if (model.Amount.HasValue && model.Amount <= 0)
                {
                    return Json(new { success = false, message = "Amount must be greater than zero." });
                }

                if (string.IsNullOrWhiteSpace(model.Reason) || model.Reason.Length > 500)
                {
                    return Json(new { success = false, message = "Reason is required and must not exceed 500 characters." });
                }

                var studentAccount = await _context.StudentAccounts
                    .FirstOrDefaultAsync(sa => sa.StudentNumber.Value == model.StudentNumber);
                if (studentAccount == null)
                    return Json(new { success = false, message = "Student account not found." });

                var currentTerm = await _mediator.Send(new GetCurrentAcademicTermQuery());
                if (currentTerm == null)
                    return Json(new { success = false, message = "No current academic term found." });

                var bpl = await _context.BillPaymentLines
                    .Include(b => b.Bills)
                    .FirstOrDefaultAsync(b => b.StudentAccountId == studentAccount.Id
                                             && b.TermId == new AcademicTermId(currentTerm.Id));
                if (bpl == null)
                    return Json(new { success = false, message = "No bill payment line found for the current term." });

                var waiverBasis = model.Percentage.HasValue ? WaiverBasis.Percentage : WaiverBasis.FixedAmount;
                foreach (var bill in bpl.Bills.ToList())
                {
                    await _mediator.Send(new ApplyFeeWaiverCommand(
                        StudentNumber: model.StudentNumber,
                        BillPaymentLineId: bpl.Id,
                        BillId: bill.Id,
                        WaiverType: WaiverType.ManagementDiscretion,
                        WaiverBasis: waiverBasis,
                        Reason: model.Reason,
                        FixedAmount: model.Amount,
                        Percentage: model.Percentage
                    ));
                }

                var successMessage = model.Percentage.HasValue
                    ? $"Fee waiver of {model.Percentage:F2}% successfully applied."
                    : $"Fee waiver of {model.Amount:C} successfully applied.";

                return Json(new { success = true, message = successMessage });
            }
            catch (InvalidOperationException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error applying fee waiver: {ex.Message}" });
            }
        }

        // POST: StudentAccount/WaiveBillItem
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> WaiveBillItem([FromBody] WaiveBillItemRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Reason))
                    return Json(new { success = false, message = "Reason is required." });

                if (request.WaiverBasis == WaiverBasis.FixedAmount && (!request.FixedAmount.HasValue || request.FixedAmount <= 0))
                    return Json(new { success = false, message = "A positive fixed amount is required." });

                if (request.WaiverBasis == WaiverBasis.Percentage && (!request.Percentage.HasValue || request.Percentage <= 0 || request.Percentage > 100))
                    return Json(new { success = false, message = "Percentage must be between 0.01 and 100." });

                await _mediator.Send(new ApplyFeeWaiverCommand(
                    StudentNumber: request.StudentNumber,
                    BillPaymentLineId: new BillPaymentLineId(request.BplId),
                    BillId: new BillId(request.BillId),
                    WaiverType: request.WaiverType,
                    WaiverBasis: request.WaiverBasis,
                    Reason: request.Reason,
                    FixedAmount: request.FixedAmount,
                    Percentage: request.Percentage
                ));

                return Json(new { success = true, message = "Waiver applied successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error applying waiver: {ex.Message}" });
            }
        }
    }

    public class WaiveBillItemRequest
    {
        public Guid BillId { get; set; }
        public Guid BplId { get; set; }
        public string StudentNumber { get; set; } = string.Empty;
        public WaiverType WaiverType { get; set; }
        public WaiverBasis WaiverBasis { get; set; }
        public string Reason { get; set; } = string.Empty;
        public decimal? FixedAmount { get; set; }
        public decimal? Percentage { get; set; }
    }
}
