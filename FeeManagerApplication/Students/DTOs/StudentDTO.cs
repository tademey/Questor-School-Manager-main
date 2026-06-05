using System;
using System.Linq;
using FeeManagerDomain.Students;

namespace FeeManagerApplication.Students.DTOs
{
    public class StudentDTO
    {
        public Guid ID { get; set; }
        public int AdmissionNumber { get; set; }
        public string StudentNumber { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{LastName} {FirstName}";
        public string Sex { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public int Age => DateTime.Now.Year - DateOfBirth.Year - (DateTime.Now.DayOfYear < DateOfBirth.DayOfYear ? 1 : 0);
        public Guid GradeID { get; set; }
        public string? GradeName { get; set; }
        public string? LevelName { get; set; }
        public DateTime GradePlacementDate { get; set; }
        public bool IsActive { get; set; }
        public string StatusText => IsActive ? "Active" : "Inactive";
        
        // New properties for inactive status details
        public StudentInactiveReason InactiveReason { get; set; }
        public DateTime? InactiveDate { get; set; }
        public string? InactiveNotes { get; set; }
        public string InactiveReasonText => InactiveReason switch
        {
            StudentInactiveReason.None => "Active",
            StudentInactiveReason.Transferred => "Transferred",
            StudentInactiveReason.Suspended => "Suspended",
            StudentInactiveReason.Withdrawn => "Withdrawn",
            StudentInactiveReason.Graduated => "Graduated",
            StudentInactiveReason.Expelled => "Expelled",
            StudentInactiveReason.Deceased => "Deceased",
            StudentInactiveReason.Other => "Other",
            _ => "Unknown"
        };

        // Contact Information
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }

        // Address Information
        public string? StreetAddress { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string FullAddress => string.Join(", ", new[] { StreetAddress, City, State, PostalCode }.Where(x => !string.IsNullOrWhiteSpace(x)));

        // Guardian Information
        public string? GuardianName { get; set; }
        public string? GuardianRelationship { get; set; }
        public string? GuardianPhone { get; set; }
        public string? GuardianEmail { get; set; }
        public string? GuardianOccupation { get; set; }

        // Religious Information
        public string? Religion { get; set; }
        public string? Denomination { get; set; }
    }
}
