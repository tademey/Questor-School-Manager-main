using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FeeManagerApplication.Grades.Commands.CreateGrade;
using FeeManagerApplication.Grades.Commands.UpdateGrade;
using FeeManagerApplication.Grades.Commands.DeleteGrade;
using FeeManagerApplication.Grades.Commands.CreateLevel;
using FeeManagerApplication.Grades.Commands.UpdateLevel;
using FeeManagerApplication.Grades.Commands.DeleteLevel;
using FeeManagerApplication.Grades.Queries.GetAllGrades;
using FeeManagerApplication.Grades.Queries.GetGradeById;
using FeeManagerApplication.Grades.Queries.GetGradesByLevel;
using FeeManagerApplication.Grades.Queries.GetAllLevels;
using FeeManagerApplication.Grades.Queries.GetLevelById;
using FeeManagerApplication.Students.Commands.BulkGraduateStudents;
using FeeManagerApplication.Students.Commands.ChangeStudentGrade;
using FeeManagerApplication.Students.Queries.GetStudent;
using FeeManagerApplication.Students.Queries.GetStudentListFiltered;
using FeeManagerDomain.Grades;
using FeeManagerDomain.Students;
using FeeManagerWeb.Models;
using MediatR;

namespace FeeManagerWeb.Controllers
{
    [Authorize]
    public class GradeController : Controller
    {
        private readonly IMediator _mediator;

        public GradeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: Grade
        public async Task<IActionResult> Index(Guid? levelId = null, string sortBy = "level")
        {
            var grades = await _mediator.Send(new GetAllGradesQuery(levelId));
            var levels = await _mediator.Send(new GetAllLevelsQuery());

            grades = sortBy.ToLower() switch
            {
                "name" => grades.OrderBy(g => g.GradeName).ToList(),
                "number" => grades.OrderBy(g => g.LevelNumber).ThenBy(g => g.GradeNumber).ToList(),
                _ => grades.OrderBy(g => g.LevelNumber).ThenBy(g => g.GradeNumber).ToList()
            };

            var gradeStudentCounts = new Dictionary<Guid, int>();
            foreach (var grade in grades)
            {
                var result = await _mediator.Send(new GetStudentListFilteredQuery(
                    GradeId: grade.Id,
                    ActiveOnly: true,
                    PageSize: 1));
                gradeStudentCounts[grade.Id] = result.TotalCount;
            }

            ViewBag.Levels = levels;
            ViewBag.SelectedLevelId = levelId;
            ViewBag.SortBy = sortBy;
            ViewBag.GradeStudentCounts = gradeStudentCounts;

            return View(grades);
        }

        // GET: Grade/LevelDetails/5
        public async Task<IActionResult> LevelDetails(Guid id)
        {
            var level = await _mediator.Send(new GetLevelByIdQuery(id));
            if (level == null) return NotFound();

            var grades = await _mediator.Send(new GetGradesByLevelQuery(id));
            ViewBag.Grades = grades;
            return View(level);
        }

        // GET: Grade/EditLevel/5
        public async Task<IActionResult> EditLevel(Guid id)
        {
            var level = await _mediator.Send(new GetLevelByIdQuery(id));
            if (level == null) return NotFound();
            return View(level);
        }

        // POST: Grade/EditLevel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditLevel(Guid id, string levelName, bool isActive)
        {
            try
            {
                await _mediator.Send(new UpdateLevelCommand(id, levelName, isActive));
                TempData["SuccessMessage"] = "Level updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error updating level: {ex.Message}";
                var level = await _mediator.Send(new GetLevelByIdQuery(id));
                if (level == null) return NotFound();
                return View(level);
            }
        }

        // GET: Grade/DeleteLevel/5
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> DeleteLevel(Guid id)
        {
            var level = await _mediator.Send(new GetLevelByIdQuery(id));
            if (level == null) return NotFound();

            var grades = await _mediator.Send(new GetGradesByLevelQuery(id));
            ViewBag.Grades = grades;
            return View(level);
        }

        // POST: Grade/DeleteLevel/5
        [HttpPost, ActionName("DeleteLevel")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> DeleteLevelConfirmed(Guid id)
        {
            try
            {
                await _mediator.Send(new DeleteLevelCommand(id));
                TempData["SuccessMessage"] = "Level deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Grade/CreateLevel
        [Authorize(Roles = "Administrator,Manager,TenantAdmin")]
        public IActionResult CreateLevel()
        {
            return View();
        }

        // POST: Grade/CreatePreschoolLevel
        [HttpPost]
        [Authorize(Roles = "Administrator,Manager,TenantAdmin")]
        public async Task<IActionResult> CreatePreschoolLevel()
        {
            try
            {
                await _mediator.Send(new CreateLevelCommand(LevelType.Preschool));
                TempData["SuccessMessage"] = "Preschool level created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(CreateLevel));
            }
        }

        // POST: Grade/CreatePrimaryLevel
        [HttpPost]
        [Authorize(Roles = "Administrator,Manager,TenantAdmin")]
        public async Task<IActionResult> CreatePrimaryLevel()
        {
            try
            {
                await _mediator.Send(new CreateLevelCommand(LevelType.Primary));
                TempData["SuccessMessage"] = "Primary level created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(CreateLevel));
            }
        }

        // POST: Grade/CreateJuniorHighSchoolLevel
        [HttpPost]
        [Authorize(Roles = "Administrator,Manager,TenantAdmin")]
        public async Task<IActionResult> CreateJuniorHighSchoolLevel()
        {
            try
            {
                await _mediator.Send(new CreateLevelCommand(LevelType.JuniorHighSchool));
                TempData["SuccessMessage"] = "Junior High School level created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(CreateLevel));
            }
        }

        // POST: Grade/CreateSeniorHighSchoolLevel
        [HttpPost]
        [Authorize(Roles = "Administrator,Manager,TenantAdmin")]
        public async Task<IActionResult> CreateSeniorHighSchoolLevel()
        {
            try
            {
                await _mediator.Send(new CreateLevelCommand(LevelType.SeniorHighSchool));
                TempData["SuccessMessage"] = "Senior High School level created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(CreateLevel));
            }
        }

        // GET: Grade/CreateGrade
        [Authorize(Roles = "Administrator,Manager,Accountant,TenantAdmin")]
        public async Task<IActionResult> CreateGrade()
        {
            ViewBag.Levels = await _mediator.Send(new GetAllLevelsQuery());
            return View();
        }

        // POST: Grade/CreateGrade
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager,Accountant,TenantAdmin")]
        public async Task<IActionResult> CreateGrade(Guid levelId, int gradeNumber, string gradeName, int maxCapacity = 60)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(gradeName))
                {
                    TempData["ErrorMessage"] = "Grade name is required.";
                    return RedirectToAction(nameof(CreateGrade));
                }

                await _mediator.Send(new CreateGradeCommand(gradeNumber, gradeName, levelId, maxCapacity));
                TempData["SuccessMessage"] = $"Grade '{gradeName}' created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error creating grade: {ex.Message}";
                return RedirectToAction(nameof(CreateGrade));
            }
        }

        // GET: Grade/EditGrade/5
        [Authorize(Roles = "Administrator,Manager,Accountant,SuperAdmin,TenantAdmin")]
        public async Task<IActionResult> EditGrade(Guid id)
        {
            var grade = await _mediator.Send(new GetGradeByIdQuery(id));
            if (grade == null) return NotFound();

            ViewBag.Levels = await _mediator.Send(new GetAllLevelsQuery());
            ViewBag.HasStudentsEnrolled = grade.CurrentEnrollment > 0;

            var enrolled = await _mediator.Send(new GetStudentListFilteredQuery(
                GradeId: id,
                ActiveOnly: true,
                PageSize: 1));
            ViewBag.CurrentEnrolledCount = enrolled.TotalCount;

            return View(grade);
        }

        // POST: Grade/EditGrade/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager,Accountant,SuperAdmin,TenantAdmin")]
        public async Task<IActionResult> EditGrade(Guid id, string gradeName, int gradeNumber, Guid levelId, bool isActive, int maxCapacity)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(gradeName))
                {
                    TempData["ErrorMessage"] = "Grade name is required.";
                    return await LoadEditGradeView(id);
                }

                await _mediator.Send(new UpdateGradeCommand(id, gradeName, gradeNumber, levelId, isActive, maxCapacity));
                TempData["SuccessMessage"] = $"Grade '{gradeName}' updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error updating grade: {ex.Message}";
                return await LoadEditGradeView(id);
            }
        }

        private async Task<IActionResult> LoadEditGradeView(Guid id)
        {
            var grade = await _mediator.Send(new GetGradeByIdQuery(id));
            if (grade == null) return NotFound();

            ViewBag.Levels = await _mediator.Send(new GetAllLevelsQuery());
            ViewBag.HasStudentsEnrolled = grade.CurrentEnrollment > 0;

            var enrolled = await _mediator.Send(new GetStudentListFilteredQuery(
                GradeId: id,
                ActiveOnly: true,
                PageSize: 1));
            ViewBag.CurrentEnrolledCount = enrolled.TotalCount;

            return View("EditGrade", grade);
        }

        // GET: Grade/DeleteGrade/5
        [Authorize(Roles = "Administrator,Manager,TenantAdmin")]
        public async Task<IActionResult> DeleteGrade(Guid id)
        {
            var grade = await _mediator.Send(new GetGradeByIdQuery(id));
            if (grade == null) return NotFound();

            var hasStudents = grade.CurrentEnrollment > 0;
            ViewBag.HasStudentsEnrolled = hasStudents;

            if (hasStudents)
                ViewBag.WarningMessage = "⚠️ This grade has students currently enrolled. You cannot delete it until all students are moved to other grades.";

            return View(grade);
        }

        // POST: Grade/DeleteGrade/5
        [HttpPost, ActionName("DeleteGrade")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager,TenantAdmin")]
        public async Task<IActionResult> DeleteGradeConfirmed(Guid id)
        {
            try
            {
                await _mediator.Send(new DeleteGradeCommand(id));
                TempData["SuccessMessage"] = "Grade deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Grade/ViewStudents/5
        public async Task<IActionResult> ViewStudents(Guid id)
        {
            var grade = await _mediator.Send(new GetGradeByIdQuery(id));
            if (grade == null)
            {
                TempData["ErrorMessage"] = "Grade not found.";
                return RedirectToAction(nameof(Index));
            }

            var studentsResult = await _mediator.Send(new GetStudentListFilteredQuery(
                GradeId: id,
                ActiveOnly: true,
                PageSize: 500));

            var activeStudents = studentsResult.Students.ToList();
            var allGrades = await _mediator.Send(new GetAllGradesQuery());

            var viewModel = new GradeStudentsViewModel
            {
                Grade = grade,
                Students = activeStudents,
                TotalStudents = activeStudents.Count,
                MaleStudents = activeStudents.Count(s => s.Sex?.ToLower() == "male" || s.Sex?.ToLower() == "m"),
                FemaleStudents = activeStudents.Count(s => s.Sex?.ToLower() == "female" || s.Sex?.ToLower() == "f"),
                AllGrades = allGrades.Where(g => g.IsActive && g.Id != id).ToList()
            };

            return View(viewModel);
        }

        // POST: Grade/MoveStudents
        [HttpPost]
        public async Task<IActionResult> MoveStudents(Guid fromGradeId, Guid toGradeId, List<Guid> studentIds)
        {
            try
            {
                if (studentIds == null || !studentIds.Any())
                {
                    TempData["ErrorMessage"] = "Please select at least one student to move.";
                    return RedirectToAction(nameof(ViewStudents), new { id = fromGradeId });
                }

                var toGrade = await _mediator.Send(new GetGradeByIdQuery(toGradeId));
                if (toGrade == null)
                {
                    TempData["ErrorMessage"] = "Target grade not found.";
                    return RedirectToAction(nameof(ViewStudents), new { id = fromGradeId });
                }

                foreach (var studentId in studentIds)
                {
                    await _mediator.Send(new ChangeStudentGradeCommand(
                        new StudentId(studentId),
                        new GradeId(toGradeId)));
                }

                TempData["SuccessMessage"] = $"Successfully moved {studentIds.Count} student(s) to {toGrade.GradeName}.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error moving students: {ex.Message}";
            }

            return RedirectToAction(nameof(ViewStudents), new { id = fromGradeId });
        }

        // POST: Grade/GraduateStudents
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GraduateStudents(List<Guid> studentIds)
        {
            Guid? fromGradeId = null;

            try
            {
                if (studentIds == null || !studentIds.Any())
                {
                    TempData["ErrorMessage"] = "Please select at least one student to graduate.";
                    return RedirectToAction(nameof(Index));
                }

                var firstStudent = await _mediator.Send(new GetStudentQuery(new StudentId(studentIds.First())));
                fromGradeId = firstStudent?.GradeID;

                await _mediator.Send(new BulkGraduateStudentsCommand(
                    studentIds,
                    "Student has successfully completed their education and graduated."));

                TempData["SuccessMessage"] = $"Successfully graduated {studentIds.Count} student(s).";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error graduating students: {ex.Message}";
            }

            if (fromGradeId.HasValue)
                return RedirectToAction(nameof(ViewStudents), new { id = fromGradeId.Value });

            return RedirectToAction(nameof(Index));
        }
    }
}
