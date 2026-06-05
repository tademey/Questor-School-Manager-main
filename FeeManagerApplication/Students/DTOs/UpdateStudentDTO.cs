using System;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.Students.DTOs
{
    public class UpdateStudentDTO
    {
        [Required]
        public Guid Id { get; set; }

        // Basic Information
        [Required(ErrorMessage = "First name is required")]
        [Display(Name = "First Name")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [Display(Name = "Last Name")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Gender")]
        [StringLength(10, ErrorMessage = "Gender cannot exceed 10 characters")]
        public string Sex { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required")]
        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Grade is required")]
        [Display(Name = "Grade")]
        public Guid GradeId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Admission number must be a positive number")]
        [Display(Name = "Admission Number")]
        public int AdmissionNumber { get; set; }

        [Display(Name = "Active Status")]
        public bool IsActive { get; set; } = true;

        // Contact Information
        [StringLength(15, ErrorMessage = "Phone number cannot exceed 15 characters")]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [Display(Name = "Email Address")]
        public string? Email { get; set; }

        // Address Information
        [StringLength(200, ErrorMessage = "Street address cannot exceed 200 characters")]
        [Display(Name = "Street Address")]
        public string? StreetAddress { get; set; }

        [StringLength(100, ErrorMessage = "City cannot exceed 100 characters")]
        [Display(Name = "City")]
        public string? City { get; set; }

        [StringLength(100, ErrorMessage = "State cannot exceed 100 characters")]
        [Display(Name = "State")]
        public string? State { get; set; }

        [StringLength(20, ErrorMessage = "Postal code cannot exceed 20 characters")]
        [Display(Name = "Postal Code")]
        public string? PostalCode { get; set; }

        // Guardian Information
        [StringLength(100, ErrorMessage = "Guardian name cannot exceed 100 characters")]
        [Display(Name = "Guardian Full Name")]
        public string? GuardianName { get; set; }

        [StringLength(50, ErrorMessage = "Relationship cannot exceed 50 characters")]
        [Display(Name = "Relationship to Student")]
        public string? GuardianRelationship { get; set; }

        [StringLength(15, ErrorMessage = "Guardian phone cannot exceed 15 characters")]
        [Display(Name = "Guardian Phone Number")]
        public string? GuardianPhone { get; set; }

        [EmailAddress(ErrorMessage = "Please enter a valid guardian email address")]
        [Display(Name = "Guardian Email")]
        public string? GuardianEmail { get; set; }

        [StringLength(100, ErrorMessage = "Guardian occupation cannot exceed 100 characters")]
        [Display(Name = "Guardian Occupation")]
        public string? GuardianOccupation { get; set; }

        // Religious Information
        [StringLength(50, ErrorMessage = "Religion cannot exceed 50 characters")]
        [Display(Name = "Religion")]
        public string? Religion { get; set; }

        [StringLength(50, ErrorMessage = "Denomination cannot exceed 50 characters")]
        [Display(Name = "Denomination")]
        public string? Denomination { get; set; }
    }
}
