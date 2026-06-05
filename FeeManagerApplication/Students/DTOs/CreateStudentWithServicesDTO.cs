using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.Students.DTOs
{
    public class CreateStudentWithServicesDTO
    {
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
        public Guid GradeID { get; set; }

        [Display(Name = "Admission Number")]
        public int? AdmissionNumber { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        // Service subscriptions
        [Display(Name = "Service Subscriptions")]
        public List<ServiceSubscriptionDTO> ServiceSubscriptions { get; set; } = new();
    }

    public class UpdateStudentWithServicesDTO
    {
        public Guid ID { get; set; }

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
        public Guid GradeID { get; set; }

        [Display(Name = "Admission Number")]
        public int? AdmissionNumber { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        // Service subscriptions
        [Display(Name = "Service Subscriptions")]
        public List<ServiceSubscriptionDTO> ServiceSubscriptions { get; set; } = new();

        // Existing subscriptions for editing
        public List<ServiceSubscriptionDTO> ExistingSubscriptions { get; set; } = new();
    }

    public class ServiceSubscriptionDTO
    {
        public Guid Id { get; set; } // For existing subscriptions
        public Guid StudentServiceId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public decimal? CustomPrice { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsSelected { get; set; } // For UI selection
        public string? Notes { get; set; }
    }
}
