using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using FeeManagerApplication.Examinations.Commands.SaveScores;
using FeeManagerApplication.Examinations.Commands.SubmitScoreSheet;
using FeeManagerApplication.Examinations.Queries.GetScoreSheetDetail;
using FeeManagerApplication.Examinations.Queries.GetSubjectTeacherAssignments;
using FeeManagerApplication.Examinations.DTOs;

namespace FeeManagerWeb.Controllers;

/// <summary>
/// Teacher-facing controller: list assigned subjects, enter/save scores, submit sheets.
/// </summary>
[Authorize]
public class ScoreEntryController : Controller
{
    private readonly IMediator _mediator;

    public ScoreEntryController(IMediator mediator) => _mediator = mediator;

    // GET: /ScoreEntry?gradeId=...&termId=...
    // Lists subjects assigned to the teacher in a given grade/term
    public async Task<IActionResult> Index(Guid gradeId, Guid termId)
    {
        var assignments = await _mediator.Send(new GetSubjectTeacherAssignmentsQuery(gradeId, termId));
        ViewBag.GradeId = gradeId;
        ViewBag.TermId = termId;
        return View(assignments);
    }

    // GET: /ScoreEntry/Enter?gradeId=...&subjectId=...&termId=...
    public async Task<IActionResult> Enter(Guid gradeId, Guid subjectId, Guid termId)
    {
        var sheet = await _mediator.Send(new GetScoreSheetDetailQuery(gradeId, subjectId, termId));
        if (sheet == null)
        {
            TempData["Error"] = "Score sheet not found. Ensure the class and subject are configured.";
            return RedirectToAction(nameof(Index), new { gradeId, termId });
        }
        ViewBag.GradeId = gradeId;
        ViewBag.SubjectId = subjectId;
        ViewBag.TermId = termId;
        return View(sheet);
    }

    // POST: /ScoreEntry/SaveScores
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveScores(Guid gradeId, Guid subjectId, Guid termId,
        List<StudentScoreInput> scores)
    {
        if (!ModelState.IsValid)
        {
            var sheet = await _mediator.Send(new GetScoreSheetDetailQuery(gradeId, subjectId, termId));
            ViewBag.GradeId = gradeId;
            ViewBag.SubjectId = subjectId;
            ViewBag.TermId = termId;
            return View("Enter", sheet);
        }

        try
        {
            await _mediator.Send(new SaveScoresCommand(gradeId, subjectId, termId, scores));
            TempData["Success"] = "Scores saved.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Enter), new { gradeId, subjectId, termId });
    }

    // POST: /ScoreEntry/Submit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(Guid gradeId, Guid subjectId, Guid termId)
    {
        try
        {
            await _mediator.Send(new SubmitScoreSheetCommand(gradeId, subjectId, termId));
            TempData["Success"] = "Score sheet submitted for review.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Enter), new { gradeId, subjectId, termId });
    }
}
