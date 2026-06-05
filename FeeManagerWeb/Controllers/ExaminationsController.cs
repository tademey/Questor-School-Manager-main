using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using FeeManagerApplication.Examinations.Commands.LockScoreSheet;
using FeeManagerApplication.Examinations.Commands.UnlockScoreSheet;
using FeeManagerApplication.Examinations.Commands.GenerateClassTermReports;
using FeeManagerApplication.Examinations.Commands.FinalizeReport;
using FeeManagerApplication.Examinations.Queries.GetScoreSheetList;
using FeeManagerApplication.Examinations.Queries.GetClassTermReports;
using FeeManagerApplication.Examinations.Queries.GetGradeSubjectAssignments;

namespace FeeManagerWeb.Controllers;

/// <summary>
/// Admin-facing controller: view score sheets, lock/unlock them, generate & finalize reports.
/// </summary>
[Authorize]
public class ExaminationsController : Controller
{
    private readonly IMediator _mediator;

    public ExaminationsController(IMediator mediator) => _mediator = mediator;

    // GET: /Examinations?gradeId=...&termId=...
    public async Task<IActionResult> Index(Guid gradeId, Guid termId)
    {
        var sheets = await _mediator.Send(new GetScoreSheetListQuery(gradeId, termId));
        ViewBag.GradeId = gradeId;
        ViewBag.TermId = termId;
        return View(sheets);
    }

    // POST: /Examinations/LockSheet
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LockSheet(Guid gradeId, Guid subjectId, Guid termId)
    {
        try
        {
            await _mediator.Send(new LockScoreSheetCommand(gradeId, subjectId, termId));
            TempData["Success"] = "Score sheet locked successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index), new { gradeId, termId });
    }

    // POST: /Examinations/UnlockSheet
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UnlockSheet(Guid gradeId, Guid subjectId, Guid termId)
    {
        try
        {
            await _mediator.Send(new UnlockScoreSheetCommand(gradeId, subjectId, termId));
            TempData["Success"] = "Score sheet unlocked.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index), new { gradeId, termId });
    }

    // POST: /Examinations/GenerateReports
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GenerateReports(Guid gradeId, Guid termId)
    {
        try
        {
            var count = await _mediator.Send(new GenerateClassTermReportsCommand(gradeId, termId));
            TempData["Success"] = $"Generated reports for {count} student(s).";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Reports), new { gradeId, termId });
    }

    // GET: /Examinations/Reports?gradeId=...&termId=...
    public async Task<IActionResult> Reports(Guid gradeId, Guid termId)
    {
        var reports = await _mediator.Send(new GetClassTermReportsQuery(gradeId, termId));
        ViewBag.GradeId = gradeId;
        ViewBag.TermId = termId;
        return View(reports);
    }

    // POST: /Examinations/FinalizeAllReports
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FinalizeAllReports(Guid gradeId, Guid termId, List<Guid> studentIds)
    {
        int done = 0;
        foreach (var sid in studentIds)
        {
            try
            {
                await _mediator.Send(new FinalizeReportCommand(sid, termId));
                done++;
            }
            catch { /* skip already-finalized */ }
        }
        TempData["Success"] = $"Finalized {done} report(s).";
        return RedirectToAction(nameof(Reports), new { gradeId, termId });
    }

    // GET: /Examinations/SubjectAssignments?gradeId=...
    public async Task<IActionResult> SubjectAssignments(Guid gradeId)
    {
        var assignments = await _mediator.Send(new GetGradeSubjectAssignmentsQuery(gradeId));
        ViewBag.GradeId = gradeId;
        return View(assignments);
    }
}
