using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using FeeManagerApplication.Examinations.Commands.SetReportRemarks;
using FeeManagerApplication.Examinations.Commands.FinalizeReport;
using FeeManagerApplication.Examinations.Queries.GetStudentTermReport;
using FeeManagerApplication.Examinations;
using FeeManagerApplication.Examinations.DTOs;
using FeeManagerDomain.Examinations;
using FeeManagerWeb.Models.Examinations;

namespace FeeManagerWeb.Controllers;

/// <summary>
/// View, annotate with remarks, download PDF, and finalize individual student report cards.
/// </summary>
[Authorize]
public class ReportCardController : Controller
{
    private readonly IMediator _mediator;
    private readonly IReportPdfService _pdfService;

    public ReportCardController(IMediator mediator, IReportPdfService pdfService)
    {
        _mediator = mediator;
        _pdfService = pdfService;
    }

    // GET: /ReportCard/View?studentId=...&termId=...
    public async Task<IActionResult> View(Guid studentId, Guid termId)
    {
        var report = await _mediator.Send(new GetStudentTermReportQuery(studentId, termId));
        if (report == null)
        {
            TempData["Error"] = "Report not yet generated for this student and term.";
            return RedirectToAction("Index", "Examinations");
        }
        return View(report);
    }

    // GET: /ReportCard/Download?studentId=...&termId=...&levelGroup=...
    public async Task<IActionResult> Download(Guid studentId, Guid termId, int levelGroup = 2)
    {
        var report = await _mediator.Send(new GetStudentTermReportQuery(studentId, termId));
        if (report == null)
            return NotFound("Report not yet generated.");

        var branding = new TenantBrandingDTO
        {
            SchoolName = HttpContext.Items["TenantName"]?.ToString() ?? "School",
        };

        var pdfBytes = _pdfService.GenerateReportPdf(report, branding, levelGroup);
        var fileName = $"Report_{report.StudentNumber}_{report.TermName}.pdf"
            .Replace(" ", "_").Replace("/", "-");

        return File(pdfBytes, "application/pdf", fileName);
    }

    // GET: /ReportCard/SetRemarks?studentId=...&termId=...
    public async Task<IActionResult> SetRemarks(Guid studentId, Guid termId)
    {
        var report = await _mediator.Send(new GetStudentTermReportQuery(studentId, termId));
        if (report == null) return NotFound();

        var vm = new SetRemarksViewModel
        {
            StudentId = studentId,
            TermId = termId,
            StudentName = report.StudentName,
            ConductRemark = report.ConductRemark,
            TeacherRemark = report.TeacherRemark,
            HeadTeacherRemark = report.HeadTeacherRemark,
            PromotionStatus = report.PromotionStatus,
            NextTermResumptionDate = report.NextTermResumptionDate
        };
        return View(vm);
    }

    // POST: /ReportCard/SetRemarks
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetRemarks(SetRemarksViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        PromotionStatus? promotionStatus = vm.PromotionStatus.HasValue
            ? (PromotionStatus)vm.PromotionStatus.Value
            : null;

        await _mediator.Send(new SetReportRemarksCommand(
            vm.StudentId,
            vm.TermId,
            vm.ConductRemark,
            vm.TeacherRemark,
            vm.HeadTeacherRemark,
            promotionStatus,
            vm.NextTermResumptionDate));

        TempData["Success"] = "Remarks saved.";
        return RedirectToAction(nameof(View), new { studentId = vm.StudentId, termId = vm.TermId });
    }

    // POST: /ReportCard/Finalize
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Finalize(Guid studentId, Guid termId)
    {
        try
        {
            await _mediator.Send(new FinalizeReportCommand(studentId, termId));
            TempData["Success"] = "Report finalized.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(View), new { studentId, termId });
    }

    // POST: /ReportCard/Unfinalize
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unfinalize(Guid studentId, Guid termId)
    {
        try
        {
            await _mediator.Send(new UnfinalizeReportCommand(studentId, termId));
            TempData["Success"] = "Report unfinalized.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(View), new { studentId, termId });
    }
}
