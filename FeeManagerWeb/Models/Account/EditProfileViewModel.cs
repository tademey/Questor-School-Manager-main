using System.ComponentModel.DataAnnotations;

namespace FeeManagerWeb.Models.Account
{
    public class EditProfileViewModel
    {
        [Required]
        [Display(Name = "First Name")]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Last Name")]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Employee Number")]
        [StringLength(20)]
        public string? EmployeeNumber { get; set; }

        [Phone]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        public string FullName => $"{LastName} {FirstName}";
    }
}
