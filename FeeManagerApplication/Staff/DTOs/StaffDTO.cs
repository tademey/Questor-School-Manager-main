using FeeManagerDomain.Staff;

namespace FeeManagerApplication.Staff.DTOs
{
    public class StaffDTO
    {
        public Guid Id { get; set; }
        public string StaffNumber { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Sex { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? NationalIdNumber { get; set; }
        public string? StreetAddress { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public StaffType StaffType { get; set; }
        public string StaffTypeText => StaffType == StaffType.Teaching ? "Teaching" : "Non-Teaching";
        public StaffCategory? StaffCategory { get; set; }
        public string? StaffCategoryText => StaffCategory switch
        {
            FeeManagerDomain.Staff.StaffCategory.Administration => "Administration",
            FeeManagerDomain.Staff.StaffCategory.Security => "Security",
            FeeManagerDomain.Staff.StaffCategory.Maintenance => "Maintenance",
            FeeManagerDomain.Staff.StaffCategory.Librarian => "Librarian",
            FeeManagerDomain.Staff.StaffCategory.LabTechnician => "Lab Technician",
            FeeManagerDomain.Staff.StaffCategory.NurseHealthStaff => "Nurse / Health Staff",
            FeeManagerDomain.Staff.StaffCategory.Other => "Other",
            _ => null
        };
        public string? Department { get; set; }
        public EmploymentType EmploymentType { get; set; }
        public string EmploymentTypeText => EmploymentType switch
        {
            FeeManagerDomain.Staff.EmploymentType.Permanent => "Permanent",
            FeeManagerDomain.Staff.EmploymentType.Contract => "Contract",
            FeeManagerDomain.Staff.EmploymentType.PartTime => "Part-Time",
            FeeManagerDomain.Staff.EmploymentType.Volunteer => "Volunteer",
            _ => EmploymentType.ToString()
        };
        public DateTime DateOfEmployment { get; set; }
        public string? Qualification { get; set; }
        public bool IsActive { get; set; }
        public StaffInactiveReason? InactiveReason { get; set; }
        public string? InactiveReasonText => InactiveReason switch
        {
            FeeManagerDomain.Staff.StaffInactiveReason.Resigned => "Resigned",
            FeeManagerDomain.Staff.StaffInactiveReason.Terminated => "Terminated",
            FeeManagerDomain.Staff.StaffInactiveReason.Retired => "Retired",
            FeeManagerDomain.Staff.StaffInactiveReason.Deceased => "Deceased",
            FeeManagerDomain.Staff.StaffInactiveReason.Other => "Other",
            _ => null
        };
        public DateTime? InactiveDate { get; set; }
        public string? InactiveNotes { get; set; }
        public bool HasUserAccount { get; set; }
        public IReadOnlyList<GradeAssignmentDTO> GradeAssignments { get; set; } = Array.Empty<GradeAssignmentDTO>();

        public static StaffDTO FromDomain(FeeManagerDomain.Staff.Staff staff) => new()
        {
            Id = staff.Id.Value,
            StaffNumber = staff.StaffNumber?.Value ?? string.Empty,
            FirstName = staff.Name.FirstName,
            LastName = staff.Name.LastName,
            FullName = staff.Name.FullName,
            Sex = staff.Sex,
            DateOfBirth = staff.DateOfBirth,
            PhoneNumber = staff.PhoneNumber,
            Email = staff.Email,
            NationalIdNumber = staff.NationalIdNumber,
            StreetAddress = staff.StreetAddress,
            City = staff.City,
            State = staff.State,
            PostalCode = staff.PostalCode,
            StaffType = staff.StaffType,
            StaffCategory = staff.StaffCategory,
            Department = staff.Department,
            EmploymentType = staff.EmploymentType,
            DateOfEmployment = staff.DateOfEmployment,
            Qualification = staff.Qualification,
            IsActive = staff.IsActive,
            InactiveReason = staff.InactiveReason,
            InactiveDate = staff.InactiveDate,
            InactiveNotes = staff.InactiveNotes,
            HasUserAccount = staff.UserId.HasValue,
            GradeAssignments = staff.GradeAssignments
                .Select(a => new GradeAssignmentDTO
                {
                    GradeId = a.GradeId,
                    IsClassTeacher = a.IsClassTeacher,
                    AssignedDate = a.AssignedDate
                })
                .ToList()
                .AsReadOnly()
        };
    }

    public class GradeAssignmentDTO
    {
        public Guid GradeId { get; set; }
        public string GradeName { get; set; } = string.Empty;
        public string LevelName { get; set; } = string.Empty;
        public bool IsClassTeacher { get; set; }
        public DateTime AssignedDate { get; set; }
    }
}
