using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using FeeManagerApplication.Examinations.Commands.CreateSubject;
using FeeManagerApplication.Examinations.Commands.AssignSubjectToGrade;
using FeeManagerApplication.Examinations.Commands.AssignTeacherToSubject;
using FeeManagerApplication.Examinations.Commands.SetGradeScale;
using FeeManagerApplication.Examinations.Queries.GetSubjectList;
using FeeManagerApplication.Examinations.Queries.GetGradeScale;
using FeeManagerApplication.Examinations.Queries.GetGradeSubjectAssignments;
using FeeManagerDomain.Examinations;
using FeeManagerWeb.Models.Examinations;

namespace FeeManagerWeb.Controllers;

/// <summary>
/// Admin: manage subjects catalogue, grade-subject assignments, teacher assignments, and grade scales.
/// </summary>
[Authorize]
public class SubjectAdminController : Controller
{
    private readonly IMediator _mediator;

    public SubjectAdminController(IMediator mediator) => _mediator = mediator;

    // ─── SUBJECTS ───────────────────────────────────────────────

    // GET: /SubjectAdmin/Subjects
    public async Task<IActionResult> Subjects(int? levelGroup = null)
    {
        LevelGroup? lg = levelGroup.HasValue ? (LevelGroup)levelGroup.Value : null;
        var subjects = await _mediator.Send(new GetSubjectListQuery(lg));
        ViewBag.LevelGroup = levelGroup;
        return View(subjects);
    }

    // GET: /SubjectAdmin/CreateSubject
    public IActionResult CreateSubject() => View(new CreateSubjectViewModel());

    // POST: /SubjectAdmin/CreateSubject
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSubject(CreateSubjectViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        try
        {
            await _mediator.Send(new CreateSubjectCommand(
                vm.Name,
                vm.Code,
                (LevelGroup)vm.LevelGroup,
                vm.IsCore,
                vm.SortOrder,
                vm.ClassScoreMaxMark,
                vm.ExamScoreMaxMark,
                vm.HasComponents));

            TempData["Success"] = "Subject created.";
            return RedirectToAction(nameof(Subjects));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }
    }

    // ─── GRADE-SUBJECT ASSIGNMENTS ───────────────────────────────

    // GET: /SubjectAdmin/GradeSubjects?gradeId=...
    public async Task<IActionResult> GradeSubjects(Guid gradeId)
    {
        var assignments = await _mediator.Send(new GetGradeSubjectAssignmentsQuery(gradeId));
        ViewBag.GradeId = gradeId;
        return View(assignments);
    }

    // POST: /SubjectAdmin/AssignSubject
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignSubject(Guid gradeId, Guid subjectId)
    {
        try
        {
            await _mediator.Send(new AssignSubjectToGradeCommand(gradeId, subjectId));
            TempData["Success"] = "Subject assigned to class.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(GradeSubjects), new { gradeId });
    }

    // POST: /SubjectAdmin/RemoveSubject
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveSubject(Guid gradeId, Guid subjectId)
    {
        try
        {
            await _mediator.Send(new RemoveSubjectFromGradeCommand(gradeId, subjectId));
            TempData["Success"] = "Subject removed from class.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(GradeSubjects), new { gradeId });
    }

    // ─── TEACHER ASSIGNMENTS ─────────────────────────────────────

    // POST: /SubjectAdmin/AssignTeacher
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignTeacher(Guid staffId, Guid gradeId, Guid subjectId, Guid termId)
    {
        try
        {
            await _mediator.Send(new AssignTeacherToSubjectCommand(staffId, gradeId, subjectId, termId));
            TempData["Success"] = "Teacher assigned.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(GradeSubjects), new { gradeId });
    }

    // ─── GRADE SCALES ────────────────────────────────────────────

    // GET: /SubjectAdmin/GradeScale?levelGroup=2
    public async Task<IActionResult> GradeScale(int levelGroup = 2)
    {
        var lg = (LevelGroup)levelGroup;
        var scale = await _mediator.Send(new GetGradeScaleQuery(lg));
        ViewBag.LevelGroup = levelGroup;
        return View(scale);
    }

    // POST: /SubjectAdmin/SaveGradeScale
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveGradeScale(int levelGroup, List<GradeScaleBandInput> bands)
    {
        try
        {
            await _mediator.Send(new SetGradeScaleCommand((LevelGroup)levelGroup, bands));
            TempData["Success"] = "Grade scale saved.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(GradeScale), new { levelGroup });
    }
}
