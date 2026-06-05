using FeeManagerApplication.Grades.Queries.GetAllGrades;
using FeeManagerApplication.Staff.Commands.ActivateStaff;
using FeeManagerApplication.Staff.Commands.AssignTeacherToGrade;
using FeeManagerApplication.Staff.Commands.CreateStaff;
using FeeManagerApplication.Staff.Commands.CreateStaffUserAccount;
using FeeManagerApplication.Staff.Commands.DeactivateStaff;
using FeeManagerApplication.Staff.Commands.RemoveTeacherFromGrade;
using FeeManagerApplication.Staff.Commands.SetClassTeacher;
using FeeManagerApplication.Staff.Commands.UpdateStaff;
using FeeManagerApplication.Staff.DTOs;
using FeeManagerApplication.Staff.Queries.GetStaff;
using FeeManagerApplication.Staff.Queries.GetStaffList;
using FeeManagerDomain.Staff;
using FeeManagerInfrastructure.Tenancy;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FeeManagerWeb.Controllers
{
    [Authorize(Roles = "TenantAdmin,Administrator,Manager")]
    public class StaffController : Controller
    {
        private readonly IMediator _mediator;
        private readonly ITenantContext _tenantContext;

        public StaffController(IMediator mediator, ITenantContext tenantContext)
        {
            _mediator = mediator;
            _tenantContext = tenantContext;
        }

        // GET: Staff
        public async Task<IActionResult> Index(StaffType? staffType, bool? isActive, string? searchText, string sortBy = "LastName", bool sortDesc = false, int page = 1)
        {
            var filter = new StaffFilterDTO
            {
                StaffType = staffType,
                IsActive = isActive ?? true,
                SearchText = searchText,
                SortBy = sortBy,
                SortDescending = sortDesc,
                Page = page,
                PageSize = 50
            };

            var result = await _mediator.Send(new GetStaffListQuery(filter));

            ViewBag.SelectedStaffType = staffType;
            ViewBag.IsActive = isActive ?? true;
            ViewBag.SearchText = searchText;
            ViewBag.SortBy = sortBy;
            ViewBag.SortDesc = sortDesc;
            ViewBag.StaffTypeList = GetStaffTypeSelectList();

            if (TempData["SuccessMessage"] != null)
                ViewBag.SuccessMessage = TempData["SuccessMessage"];
            if (TempData["ErrorMessage"] != null)
                ViewBag.ErrorMessage = TempData["ErrorMessage"];

            return View(result);
        }

        // GET: Staff/Inactive
        public async Task<IActionResult> Inactive(StaffType? staffType, string? searchText, int page = 1)
        {
            var filter = new StaffFilterDTO
            {
                StaffType = staffType,
                IsActive = false,
                SearchText = searchText,
                Page = page,
                PageSize = 50
            };

            var result = await _mediator.Send(new GetStaffListQuery(filter));

            ViewBag.SelectedStaffType = staffType;
            ViewBag.SearchText = searchText;
            ViewBag.StaffTypeList = GetStaffTypeSelectList();

            return View(result);
        }

        // GET: Staff/Details/{id}
        public async Task<IActionResult> Details(Guid id)
        {
            var staff = await _mediator.Send(new GetStaffQuery(id));
            if (staff == null) return NotFound();

            if (TempData["SuccessMessage"] != null)
                ViewBag.SuccessMessage = TempData["SuccessMessage"];
            if (TempData["ErrorMessage"] != null)
                ViewBag.ErrorMessage = TempData["ErrorMessage"];

            return View(staff);
        }

        // GET: Staff/Create
        public IActionResult Create()
        {
            PopulateFormViewData();
            return View(new CreateStaffDTO { DateOfEmployment = DateTime.Today });
        }

        // POST: Staff/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateStaffDTO model)
        {
            if (!ModelState.IsValid)
            {
                PopulateFormViewData();
                return View(model);
            }

            var tenantId = _tenantContext.CurrentTenantId
                ?? throw new InvalidOperationException("Tenant context is not available.");

            try
            {
                var staffId = await _mediator.Send(new CreateStaffCommand(
                    FirstName: model.FirstName,
                    LastName: model.LastName,
                    Sex: model.Sex,
                    StaffType: model.StaffType,
                    EmploymentType: model.EmploymentType,
                    DateOfEmployment: model.DateOfEmployment,
                    TenantId: tenantId,
                    StaffCategory: model.StaffCategory,
                    Department: model.Department,
                    DateOfBirth: model.DateOfBirth,
                    PhoneNumber: model.PhoneNumber,
                    Email: model.Email,
                    NationalIdNumber: model.NationalIdNumber,
                    StreetAddress: model.StreetAddress,
                    City: model.City,
                    State: model.State,
                    PostalCode: model.PostalCode,
                    Qualification: model.Qualification
                ));

                TempData["SuccessMessage"] = $"Staff member {model.FirstName} {model.LastName} created successfully.";
                return RedirectToAction(nameof(Details), new { id = staffId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                PopulateFormViewData();
                return View(model);
            }
        }

        // GET: Staff/Edit/{id}
        public async Task<IActionResult> Edit(Guid id)
        {
            var staff = await _mediator.Send(new GetStaffQuery(id));
            if (staff == null) return NotFound();

            var model = new UpdateStaffDTO
            {
                Id = id,
                StaffNumber = staff.StaffNumber,
                FirstName = staff.FirstName,
                LastName = staff.LastName,
                Sex = staff.Sex,
                StaffType = staff.StaffType,
                StaffCategory = staff.StaffCategory,
                Department = staff.Department,
                EmploymentType = staff.EmploymentType,
                DateOfEmployment = staff.DateOfEmployment,
                DateOfBirth = staff.DateOfBirth,
                PhoneNumber = staff.PhoneNumber,
                Email = staff.Email,
                NationalIdNumber = staff.NationalIdNumber,
                StreetAddress = staff.StreetAddress,
                City = staff.City,
                State = staff.State,
                PostalCode = staff.PostalCode,
                Qualification = staff.Qualification
            };

            PopulateFormViewData();
            return View(model);
        }

        // POST: Staff/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, UpdateStaffDTO model)
        {
            if (id != model.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                PopulateFormViewData();
                return View(model);
            }

            try
            {
                await _mediator.Send(new UpdateStaffCommand(
                    StaffId: model.Id,
                    FirstName: model.FirstName,
                    LastName: model.LastName,
                    Sex: model.Sex,
                    StaffType: model.StaffType,
                    EmploymentType: model.EmploymentType,
                    DateOfEmployment: model.DateOfEmployment,
                    StaffCategory: model.StaffCategory,
                    Department: model.Department,
                    DateOfBirth: model.DateOfBirth,
                    PhoneNumber: model.PhoneNumber,
                    Email: model.Email,
                    NationalIdNumber: model.NationalIdNumber,
                    StreetAddress: model.StreetAddress,
                    City: model.City,
                    State: model.State,
                    PostalCode: model.PostalCode,
                    Qualification: model.Qualification
                ));

                TempData["SuccessMessage"] = "Staff member updated successfully.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                PopulateFormViewData();
                return View(model);
            }
        }

        // GET: Staff/Deactivate/{id}
        public async Task<IActionResult> Deactivate(Guid id)
        {
            var staff = await _mediator.Send(new GetStaffQuery(id));
            if (staff == null) return NotFound();
            if (!staff.IsActive) return RedirectToAction(nameof(Details), new { id });

            ViewBag.StaffName = staff.FullName;
            return View(new DeactivateStaffDTO { StaffId = id });
        }

        // POST: Staff/Deactivate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(DeactivateStaffDTO model)
        {
            if (!ModelState.IsValid)
            {
                var staff = await _mediator.Send(new GetStaffQuery(model.StaffId));
                ViewBag.StaffName = staff?.FullName;
                return View(model);
            }

            try
            {
                await _mediator.Send(new DeactivateStaffCommand(model.StaffId, model.Reason, model.Notes));
                TempData["SuccessMessage"] = "Staff member has been deactivated.";
                return RedirectToAction(nameof(Details), new { id = model.StaffId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                var staff = await _mediator.Send(new GetStaffQuery(model.StaffId));
                ViewBag.StaffName = staff?.FullName;
                return View(model);
            }
        }

        // POST: Staff/Activate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(Guid id)
        {
            try
            {
                await _mediator.Send(new ActivateStaffCommand(id));
                TempData["SuccessMessage"] = "Staff member has been reactivated.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Staff/GradeAssignments/{id}
        public async Task<IActionResult> GradeAssignments(Guid id)
        {
            var staff = await _mediator.Send(new GetStaffQuery(id));
            if (staff == null) return NotFound();
            if (staff.StaffType != StaffType.Teaching)
                return RedirectToAction(nameof(Details), new { id });

            var grades = await _mediator.Send(new GetAllGradesQuery());
            var assignedGradeIds = staff.GradeAssignments.Select(a => a.GradeId).ToHashSet();
            ViewBag.AvailableGrades = new SelectList(
                grades.Where(g => !assignedGradeIds.Contains(g.Id)),
                "Id", "GradeName");

            if (TempData["SuccessMessage"] != null)
                ViewBag.SuccessMessage = TempData["SuccessMessage"];
            if (TempData["ErrorMessage"] != null)
                ViewBag.ErrorMessage = TempData["ErrorMessage"];

            return View(staff);
        }

        // POST: Staff/AssignGrade
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignGrade(Guid staffId, Guid gradeId, bool isClassTeacher)
        {
            try
            {
                await _mediator.Send(new AssignTeacherToGradeCommand(staffId, gradeId, isClassTeacher));
                TempData["SuccessMessage"] = "Grade assignment added successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(GradeAssignments), new { id = staffId });
        }

        // POST: Staff/RemoveGrade
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveGrade(Guid staffId, Guid gradeId)
        {
            try
            {
                await _mediator.Send(new RemoveTeacherFromGradeCommand(staffId, gradeId));
                TempData["SuccessMessage"] = "Grade assignment removed.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(GradeAssignments), new { id = staffId });
        }

        // POST: Staff/SetClassTeacher
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetClassTeacher(Guid staffId, Guid gradeId)
        {
            try
            {
                await _mediator.Send(new SetClassTeacherCommand(staffId, gradeId));
                TempData["SuccessMessage"] = "Class teacher designation updated.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(GradeAssignments), new { id = staffId });
        }

        // GET: Staff/CreateUserAccount/{id}
        [Authorize(Roles = "TenantAdmin")]
        public async Task<IActionResult> CreateUserAccount(Guid id)
        {
            var staff = await _mediator.Send(new GetStaffQuery(id));
            if (staff == null) return NotFound();
            if (staff.HasUserAccount)
            {
                TempData["ErrorMessage"] = "This staff member already has a login account.";
                return RedirectToAction(nameof(Details), new { id });
            }

            ViewBag.StaffName = staff.FullName;
            ViewBag.StaffId = id;
            ViewBag.SuggestedEmail = staff.Email;
            return View();
        }

        // POST: Staff/CreateUserAccount
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "TenantAdmin")]
        public async Task<IActionResult> CreateUserAccount(Guid staffId, string email, string? phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                ModelState.AddModelError("email", "Email address is required.");
                var staffRecord = await _mediator.Send(new GetStaffQuery(staffId));
                ViewBag.StaffName = staffRecord?.FullName;
                ViewBag.StaffId = staffId;
                return View();
            }

            try
            {
                var result = await _mediator.Send(new CreateStaffUserAccountCommand(staffId, email, phoneNumber));
                if (result.IsSuccessful)
                {
                    ViewBag.TemporaryPassword = result.TemporaryPassword;
                    ViewBag.Email = email;
                    var staffRecord = await _mediator.Send(new GetStaffQuery(staffId));
                    ViewBag.StaffName = staffRecord?.FullName;
                    ViewBag.StaffId = staffId;
                    return View("CreateUserAccountSuccess");
                }

                ModelState.AddModelError(string.Empty, result.Error ?? "Failed to create account.");
                var staff = await _mediator.Send(new GetStaffQuery(staffId));
                ViewBag.StaffName = staff?.FullName;
                ViewBag.StaffId = staffId;
                return View();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                var staff = await _mediator.Send(new GetStaffQuery(staffId));
                ViewBag.StaffName = staff?.FullName;
                ViewBag.StaffId = staffId;
                return View();
            }
        }

        private void PopulateFormViewData()
        {
            ViewBag.StaffTypeList = GetStaffTypeSelectList();
            ViewBag.StaffCategoryList = GetStaffCategorySelectList();
            ViewBag.EmploymentTypeList = GetEmploymentTypeSelectList();
            ViewBag.SexList = new SelectList(new[] { "Male", "Female" });
        }

        private static SelectList GetStaffTypeSelectList() =>
            new(new[]
            {
                new { Value = (int)StaffType.Teaching, Text = "Teaching" },
                new { Value = (int)StaffType.NonTeaching, Text = "Non-Teaching" }
            }, "Value", "Text");

        private static SelectList GetStaffCategorySelectList() =>
            new(new[]
            {
                new { Value = (int)StaffCategory.Administration, Text = "Administration" },
                new { Value = (int)StaffCategory.Security, Text = "Security" },
                new { Value = (int)StaffCategory.Maintenance, Text = "Maintenance" },
                new { Value = (int)StaffCategory.Librarian, Text = "Librarian" },
                new { Value = (int)StaffCategory.LabTechnician, Text = "Lab Technician" },
                new { Value = (int)StaffCategory.NurseHealthStaff, Text = "Nurse / Health Staff" },
                new { Value = (int)StaffCategory.Other, Text = "Other" }
            }, "Value", "Text");

        private static SelectList GetEmploymentTypeSelectList() =>
            new(new[]
            {
                new { Value = (int)EmploymentType.Permanent, Text = "Permanent" },
                new { Value = (int)EmploymentType.Contract, Text = "Contract" },
                new { Value = (int)EmploymentType.PartTime, Text = "Part-Time" },
                new { Value = (int)EmploymentType.Volunteer, Text = "Volunteer" }
            }, "Value", "Text");
    }
}
