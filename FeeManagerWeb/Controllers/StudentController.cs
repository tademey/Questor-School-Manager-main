using FeeManagerApplication.Grades.DTOs;
using FeeManagerApplication.Grades.Queries.GetAllGrades;
using FeeManagerApplication.Grades.Queries.GetAllLevels;
using FeeManagerApplication.Grades.Queries.GetGradeById;
using FeeManagerApplication.StudentServices.Queries.GetServiceCatalogue;
using FeeManagerApplication.StudentServices.Queries.GetAllSubscriptionsForStudent;
using FeeManagerApplication.Students.Commands.ActivateStudent;
using FeeManagerApplication.Students.Commands.ChangeStudentGrade;
using FeeManagerApplication.Students.Commands.CreateStudent;
using FeeManagerApplication.Students.Commands.DeactivateStudent;
using FeeManagerApplication.Students.Commands.UpdateStudent;
using FeeManagerApplication.Students.DTOs;
using FeeManagerApplication.Students.Queries.GetStudent;
using FeeManagerApplication.Students.Queries.GetStudentListFiltered;
using FeeManagerDomain.Grades;
using FeeManagerDomain.Students;
using FeeManagerInfrastructure.Tenancy;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using FeeManagerWeb.Models;

namespace FeeManagerWeb.Controllers
{
    [Authorize]
    public class StudentController : Controller
    {
        private readonly IMediator _mediator;
        private readonly ITenantContext _tenantContext;

        public StudentController(IMediator mediator, ITenantContext tenantContext)
        {
            _mediator = mediator;
            _tenantContext = tenantContext;
        }

        public async Task<IActionResult> Index(Guid? gradeId, Guid? levelId, string? searchText, string sortBy = "LastName", bool sortDesc = false, int page = 1)
        {
            var result = await _mediator.Send(new GetStudentListFilteredQuery(
                GradeId: gradeId,
                LevelId: levelId,
                ActiveOnly: true,
                SearchText: searchText,
                SortBy: sortBy,
                SortDescending: sortDesc,
                Page: page,
                PageSize: 50));

            ViewBag.Grades = await GetGradesSelectListAsync();
            ViewBag.Levels = await GetLevelsSelectListAsync();
            ViewBag.SelectedGradeId = gradeId;
            ViewBag.SelectedLevelId = levelId;
            ViewBag.SearchText = searchText;
            ViewBag.SortBy = sortBy;
            ViewBag.SortDesc = sortDesc;
            ViewBag.CurrentPage = page;
            ViewBag.IsInactiveView = false;

            if (TempData["SuccessMessage"] != null)
                ViewBag.SuccessMessage = TempData["SuccessMessage"];
            if (TempData["ErrorMessage"] != null)
                ViewBag.ErrorMessage = TempData["ErrorMessage"];

            return View(result);
        }

        public async Task<IActionResult> Inactive(Guid? gradeId, Guid? levelId, int? inactiveReason, string? searchText, string sortBy = "LastName", bool sortDesc = false, int page = 1)
        {
            var result = await _mediator.Send(new GetStudentListFilteredQuery(
                GradeId: gradeId,
                LevelId: levelId,
                ActiveOnly: false,
                SearchText: searchText,
                SortBy: sortBy,
                SortDescending: sortDesc,
                Page: page,
                PageSize: 50,
                InactiveReason: inactiveReason));

            ViewBag.Grades = await GetGradesSelectListAsync();
            ViewBag.Levels = await GetLevelsSelectListAsync();
            ViewBag.SelectedGradeId = gradeId;
            ViewBag.SelectedLevelId = levelId;
            ViewBag.SelectedInactiveReason = inactiveReason;
            ViewBag.SearchText = searchText;
            ViewBag.SortBy = sortBy;
            ViewBag.SortDesc = sortDesc;
            ViewBag.CurrentPage = page;
            ViewBag.IsInactiveView = true;

            if (TempData["SuccessMessage"] != null)
                ViewBag.SuccessMessage = TempData["SuccessMessage"];
            if (TempData["ErrorMessage"] != null)
                ViewBag.ErrorMessage = TempData["ErrorMessage"];

            return View("Index", result);
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var student = await _mediator.Send(new GetStudentQuery(new StudentId(id)));
            if (student == null) 
            {
                TempData["ErrorMessage"] = "Student not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

    [Authorize(Roles = "Administrator,Manager,Accountant,TenantAdmin")]
        public async Task<IActionResult> Create(Guid? gradeId = null)
        {
            if (gradeId.HasValue)
            {
                var grade = await _mediator.Send(new GetGradeByIdQuery(gradeId.Value));
                if (grade == null)
                {
                    TempData["ErrorMessage"] = "The specified grade does not exist.";
                    return RedirectToAction("Index", "Grade");
                }
                if (!grade.IsActive)
                {
                    TempData["ErrorMessage"] = "Cannot create student for an inactive grade. Please select an active grade.";
                    return RedirectToAction("Index", "Grade");
                }
            }
            
            var dto = new CreateStudentDTO
            {
                DateOfBirth = new DateTime(DateTime.Now.Year - 5, 1, 1)
            };
            
            if (gradeId.HasValue)
                dto.GradeId = gradeId.Value;
            
            await PopulateCreateViewData();
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrator,Manager,Accountant,TenantAdmin")]
        public async Task<IActionResult> Create(CreateStudentDTO dto)
        {
            if (dto.GradeId != Guid.Empty)
            {
                var grade = await _mediator.Send(new GetGradeByIdQuery(dto.GradeId));
                if (grade == null)
                {
                    ModelState.AddModelError("GradeId", "The specified grade does not exist.");
                }
                else if (!grade.IsActive)
                {
                    ModelState.AddModelError("GradeId", "Cannot create student for an inactive grade. Please select an active grade.");
                }
            }
            
            if (!ModelState.IsValid)
            {
                await PopulateCreateViewData();
                return View(dto);
            }

            try
            {
                var tenantId = _tenantContext.CurrentTenantId
                    ?? throw new InvalidOperationException("No tenant context available");

                var newStudentId = await _mediator.Send(new CreateStudentCommand(
                    FirstName: dto.FirstName,
                    LastName: dto.LastName,
                    Sex: dto.Sex,
                    DateOfBirth: dto.DateOfBirth,
                    GradeId: new GradeId(dto.GradeId),
                    TenantId: tenantId,
                    PhoneNumber: dto.PhoneNumber,
                    Email: dto.Email,
                    HomeAddress: dto.StreetAddress,
                    City: dto.City,
                    State: dto.State,
                    PostalCode: dto.PostalCode,
                    GuardianName: dto.GuardianName,
                    GuardianRelationship: dto.GuardianRelationship,
                    GuardianPhone: dto.GuardianPhone,
                    GuardianEmail: dto.GuardianEmail,
                    GuardianOccupation: dto.GuardianOccupation,
                    Religion: dto.Religion,
                    Denomination: dto.Denomination));

                TempData["SuccessMessage"] = "Student created successfully.";
                return RedirectToAction(nameof(Details), new { id = newStudentId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error creating student: {ex.Message}");
                await PopulateCreateViewData();
                return View(dto);
            }
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var student = await _mediator.Send(new GetStudentQuery(new StudentId(id)));
            if (student == null) 
            {
                TempData["ErrorMessage"] = "Student not found.";
                return RedirectToAction(nameof(Index));
            }

            var dto = new UpdateStudentDTO
            {
                Id = student.ID,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Sex = student.Sex,
                DateOfBirth = student.DateOfBirth,
                GradeId = student.GradeID,
                AdmissionNumber = student.AdmissionNumber,
                IsActive = student.IsActive,
                PhoneNumber = student.PhoneNumber,
                Email = student.Email,
                StreetAddress = student.StreetAddress,
                City = student.City,
                State = student.State,
                PostalCode = student.PostalCode,
                GuardianName = student.GuardianName,
                GuardianRelationship = student.GuardianRelationship,
                GuardianPhone = student.GuardianPhone,
                GuardianEmail = student.GuardianEmail,
                GuardianOccupation = student.GuardianOccupation,
                Religion = student.Religion,
                Denomination = student.Denomination
            };
            
            ViewBag.StudentNumber = student.StudentNumber;
            ViewBag.Grades = await GetGradesSelectListAsync();
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateStudentDTO dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Grades = await GetGradesSelectListAsync();
                return View(dto);
            }

            try
            {
                var studentId = new StudentId(dto.Id);
                await _mediator.Send(new UpdateStudentCommand(
                    StudentId: studentId,
                    FirstName: dto.FirstName,
                    LastName: dto.LastName,
                    Sex: dto.Sex,
                    DateOfBirth: dto.DateOfBirth,
                    PhoneNumber: dto.PhoneNumber,
                    Email: dto.Email,
                    HomeAddress: dto.StreetAddress,
                    City: dto.City,
                    State: dto.State,
                    PostalCode: dto.PostalCode,
                    GuardianName: dto.GuardianName,
                    GuardianRelationship: dto.GuardianRelationship,
                    GuardianPhone: dto.GuardianPhone,
                    GuardianEmail: dto.GuardianEmail,
                    GuardianOccupation: dto.GuardianOccupation,
                    Religion: dto.Religion,
                    Denomination: dto.Denomination));

                // Handle grade change separately
                var currentStudent = await _mediator.Send(new GetStudentQuery(studentId));
                if (currentStudent != null && currentStudent.GradeID != dto.GradeId && dto.GradeId != Guid.Empty)
                {
                    await _mediator.Send(new ChangeStudentGradeCommand(studentId, new GradeId(dto.GradeId)));
                }

                TempData["SuccessMessage"] = "Student updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error updating student: {ex.Message}");
                ViewBag.Grades = await GetGradesSelectListAsync();
                return View(dto);
            }
        }

        // New action for editing student with services
        public async Task<IActionResult> EditWithServices(Guid id)
        {
            var student = await _mediator.Send(new GetStudentQuery(new StudentId(id)));
            if (student == null)
            {
                TempData["ErrorMessage"] = "Student not found.";
                return RedirectToAction(nameof(Index));
            }

            var dto = new UpdateStudentWithServicesDTO
            {
                ID = student.ID,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Sex = student.Sex,
                DateOfBirth = student.DateOfBirth,
                GradeID = student.GradeID,
                AdmissionNumber = student.AdmissionNumber,
                IsActive = student.IsActive
            };

            ViewBag.StudentNumber = student.StudentNumber;
            await PopulateEditWithServicesViewData(dto);
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditWithServices(UpdateStudentWithServicesDTO dto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateEditWithServicesViewData(dto);
                return View(dto);
            }

            try
            {
                var updateStudentDto = new UpdateStudentCommand(
                    StudentId: new StudentId(dto.ID),
                    FirstName: dto.FirstName,
                    LastName: dto.LastName,
                    Sex: dto.Sex,
                    DateOfBirth: dto.DateOfBirth);

                await _mediator.Send(updateStudentDto);

                TempData["SuccessMessage"] = "Student updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error updating student: {ex.Message}");
                await PopulateEditWithServicesViewData(dto);
                return View(dto);
            }
        }

        [Authorize(Roles = "Administrator,Manager")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var student = await _mediator.Send(new GetStudentQuery(new StudentId(id)));
            if (student == null) 
            {
                TempData["ErrorMessage"] = "Student not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            // No DeleteStudentCommand exists; redirect with error
            TempData["ErrorMessage"] = "Student deletion is not supported. Please deactivate the student instead.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ActivateStudent(Guid id)
        {
            try
            {
                await _mediator.Send(new ActivateStudentCommand(new StudentId(id)));
                TempData["SuccessMessage"] = "Student activated successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error activating student: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> DeactivateStudent(Guid id)
        {
            var student = await _mediator.Send(new GetStudentQuery(new StudentId(id)));
            if (student == null)
            {
                TempData["ErrorMessage"] = "Student not found.";
                return RedirectToAction(nameof(Index));
            }

            if (!student.IsActive)
            {
                TempData["ErrorMessage"] = "Student is already inactive.";
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new DeactivateStudentViewModel
            {
                StudentId = student.ID,
                StudentName = student.FullName,
                StudentNumber = student.StudentNumber
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeactivateStudent(DeactivateStudentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _mediator.Send(new DeactivateStudentCommand(
                    StudentId: new StudentId(model.StudentId),
                    Reason: model.Reason,
                    Notes: model.Notes ?? string.Empty));

                TempData["SuccessMessage"] = $"Student deactivated successfully with reason: {model.Reason}.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deactivating student: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        // Keep the old method for backward compatibility (quick deactivation)
        [HttpPost]
        public async Task<IActionResult> QuickDeactivateStudent(Guid id)
        {
            try
            {
                await _mediator.Send(new DeactivateStudentCommand(
                    StudentId: new StudentId(id),
                    Reason: StudentInactiveReason.Withdrawn,
                    Notes: "Quick deactivation"));
                TempData["SuccessMessage"] = "Student deactivated successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deactivating student: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<SelectList> GetGradesSelectListAsync()
        {
            var grades = await _mediator.Send(new GetAllGradesQuery());
            var gradeList = grades
                .Where(g => g.IsActive)
                .Select(g => new 
                {
                    ID = g.Id,
                    DisplayText = g.FullDisplayName
                })
                .ToList();
            
            return new SelectList(gradeList, "ID", "DisplayText");
        }

        private async Task<SelectList> GetLevelsSelectListAsync()
        {
            var levels = await _mediator.Send(new GetAllLevelsQuery());
            var levelList = levels
                .Select(l => new 
                {
                    ID = l.Id,
                    DisplayText = l.LevelName
                })
                .ToList();
            
            return new SelectList(levelList, "ID", "DisplayText");
        }

        private async Task PopulateCreateWithServicesViewData(CreateStudentWithServicesDTO dto)
        {
            ViewBag.Grades = await GetGradesSelectListAsync();
            
            // Get available services
            var services = await _mediator.Send(new GetServiceCatalogueQuery());
            dto.ServiceSubscriptions = services.Select(s => new ServiceSubscriptionDTO
            {
                StudentServiceId = s.Id,
                ServiceName = s.Name,
                BasePrice = s.BasePrice,
                CustomPrice = s.BasePrice, // Default to base price
                StartDate = DateTime.Today,
                IsSelected = false
            }).ToList();
        }

        private async Task PopulateCreateViewData()
        {
            ViewBag.Grades = await GetGradesSelectListAsync();
        }

        private async Task PopulateEditWithServicesViewData(UpdateStudentWithServicesDTO dto)
        {
            ViewBag.Grades = await GetGradesSelectListAsync();
            
            // Get available services
            var services = await _mediator.Send(new GetServiceCatalogueQuery());
            dto.ServiceSubscriptions = services.Select(s => new ServiceSubscriptionDTO
            {
                StudentServiceId = s.Id,
                ServiceName = s.Name,
                BasePrice = s.BasePrice,
                CustomPrice = s.BasePrice,
                StartDate = DateTime.Today,
                IsSelected = false
            }).ToList();

            // Get existing subscriptions for this student
            var existingSubscriptions = await _mediator.Send(new GetAllSubscriptionsForStudentQuery(new StudentId(dto.ID)));
            dto.ExistingSubscriptions = existingSubscriptions.Select(sub => new ServiceSubscriptionDTO
            {
                Id = sub.Id,
                StudentServiceId = sub.StudentServiceId,
                ServiceName = sub.ServiceName,
                BasePrice = sub.EffectivePrice,
                CustomPrice = sub.CustomPrice,
                StartDate = sub.StartDate,
                EndDate = sub.EndDate,
                IsActive = sub.Status == "Active"
            }).ToList();
        }
    }
}
