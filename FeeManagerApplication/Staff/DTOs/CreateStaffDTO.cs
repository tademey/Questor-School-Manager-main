using System.ComponentModel.DataAnnotations;
using FeeManagerDomain.Staff;

namespace FeeManagerApplication.Staff.DTOs
{
    public class CreateStaffDTO
    {
        [Required]
        [Display(Name = "First Name")]
        [StringLength(50, MinimumLength = 2)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Last Name")]
        [StringLength(50, MinimumLength = 2)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Sex")]
        public string Sex { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Staff Type")]
        public StaffType StaffType { get; set; }

        [Display(Name = "Staff Category")]
        public StaffCategory? StaffCategory { get; set; }

        [Display(Name = "Department")]
        [StringLength(100)]
        public string? Department { get; set; }

        [Required]
        [Display(Name = "Employment Type")]
        public EmploymentType EmploymentType { get; set; }

        [Required]
        [Display(Name = "Date of Employment")]
        [DataType(DataType.Date)]
        public DateTime DateOfEmployment { get; set; }

        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Display(Name = "Phone Number")]
        [Phone]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Email Address")]
        [EmailAddress]
        public string? Email { get; set; }

        [Display(Name = "National ID Number")]
        [StringLength(50)]
        public string? NationalIdNumber { get; set; }

        [Display(Name = "Street Address")]
        [StringLength(200)]
        public string? StreetAddress { get; set; }

        [Display(Name = "City")]
        [StringLength(100)]
        public string? City { get; set; }

        [Display(Name = "State / Region")]
        [StringLength(100)]
        public string? State { get; set; }

        [Display(Name = "Postal Code")]
        [StringLength(20)]
        public string? PostalCode { get; set; }

        [Display(Name = "Qualification")]
        [StringLength(200)]
        public string? Qualification { get; set; }
    }

    public class UpdateStaffDTO : CreateStaffDTO
    {
        [Required]
        public Guid Id { get; set; }

        [Display(Name = "Staff Number")]
        public string StaffNumber { get; set; } = string.Empty;
    }
}
