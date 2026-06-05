using System.ComponentModel.DataAnnotations;
using FeeManagerDomain.Tenancy;

namespace FeeManagerWeb.Models
{
    public class CreateTenantViewModel
    {
    [Required]
    [StringLength(100)]
    [Display(Name = "School Name")]
        public string Name { get; set; } = string.Empty;

    // Optional because we are using a shared database with row-based security
    [StringLength(100)]
    [Display(Name = "Database Name (optional)")]
    public string? DatabaseName { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "School Email")]
        public string ContactEmail { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Subscription Type")]
    public TenantSubscription SubscriptionType { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Time Zone")]
    public string TimeZone { get; set; } = "UTC";

    [Required]
    [StringLength(10)]
    [Display(Name = "Currency")]
    public string Currency { get; set; } = "USD";

    // --- School Information ---
    [StringLength(200)]
    [Display(Name = "School Name")]
    public string? SchoolName { get; set; }

    [StringLength(500)]
    [Display(Name = "Digital Address")]
    public string? Address { get; set; }

    [StringLength(100)]
    [Display(Name = "City")]
    public string? City { get; set; }

    [StringLength(100)]
    [Display(Name = "State/Province")]
    public string? State { get; set; }

    [StringLength(20)]
    [Display(Name = "Postal Address")]
    public string? PostalCode { get; set; }

    [StringLength(100)]
    [Display(Name = "Country")]
    public string? Country { get; set; }

    [StringLength(20)]
    [Display(Name = "Phone")]
    public string? Phone { get; set; }

    [StringLength(20)]
    [Display(Name = "Fax")]
    public string? Fax { get; set; }

    [StringLength(255)]
    [EmailAddress]
    [Display(Name = "School Email")]
    public string? Email { get; set; }

    [StringLength(255)]
    [Display(Name = "Website")]
    public string? Website { get; set; }

    [StringLength(100)]
    [Display(Name = "Principal Name")]
    public string? PrincipalName { get; set; }

    [StringLength(255)]
    [EmailAddress]
    [Display(Name = "Principal Email")]
    public string? PrincipalEmail { get; set; }

    [StringLength(20)]
    [Display(Name = "Principal Phone")]
    public string? PrincipalPhone { get; set; }

    [StringLength(50)]
    [Display(Name = "Registration Number")]
    public string? RegistrationNumber { get; set; }

    [StringLength(50)]
    [Display(Name = "Tax Number")]
    public string? TaxNumber { get; set; }

    [StringLength(1000)]
    [Display(Name = "School Motto")]
    public string? Motto { get; set; }

    [StringLength(2000)]
    [Display(Name = "School Description")]
    public string? Description { get; set; }

    // --- Embedded Initial Tenant Admin Creation ---
    [Required]
    [StringLength(100)]
    [Display(Name = "Admin First Name")]
    public string AdminFirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "Admin Last Name")]
    public string AdminLastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [Display(Name = "Admin Email")]
    public string AdminEmail { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "Admin Employee No. (optional)")]
    public string? AdminEmployeeNumber { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 6)]
    [DataType(DataType.Password)]
    [Display(Name = "Admin Password")]
    public string AdminPassword { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Confirm Admin Password")]
    [Compare("AdminPassword", ErrorMessage = "The password and confirmation password do not match.")]
    public string AdminConfirmPassword { get; set; } = string.Empty;
    }

    public class EditTenantViewModel : CreateTenantViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;
    }

    public class CreateTenantAdminViewModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [StringLength(20)]
        [Display(Name = "Employee Number")]
        public string? EmployeeNumber { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Tenant")]
        public int TenantId { get; set; }

        public string TenantName { get; set; } = string.Empty;
    }

    public class SuperAdminDashboardViewModel
    {
        public int TotalTenants { get; set; }
        public int ActiveTenants { get; set; }
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public List<Tenant> RecentTenants { get; set; } = new();
        public int SystemHealthPercentage { get; set; }
        public SystemHealthViewModel SystemHealth { get; set; } = new();
    }

    public class TenantSummaryViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string SubscriptionType { get; set; } = string.Empty;
    }

    public class TenantManagementViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public TenantSubscription SubscriptionType { get; set; }
        public int UserCount { get; set; }
        public string DatabaseName { get; set; } = string.Empty;
        public string? TimeZone { get; set; }
        public string? Currency { get; set; }
    }

    public class SystemHealthViewModel
    {
        public string DatabaseConnection { get; set; } = "Unknown";
        public string RedisConnection { get; set; } = "Unknown";
        public string EmailService { get; set; } = "Unknown";
        public string FileStorage { get; set; } = "Unknown";
        public int OverallHealthPercentage { get; set; }
        public DateTime LastCheck { get; set; } = DateTime.UtcNow;
    }

    public class AuditLogViewModel
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalLogs { get; set; }
        public List<AuditLogEntry> Logs { get; set; } = new();
    }

    public class AuditLogEntry
    {
        public DateTime Timestamp { get; set; }
        public string User { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
    }

    public class TenantDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
        public TenantSubscription SubscriptionType { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
        public string TimeZone { get; set; } = "UTC";
        public string Currency { get; set; } = "USD";
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int InactiveUsers { get; set; }
    }

    public class SchoolSettingsViewModel
    {
        [StringLength(200)]
        [Display(Name = "School Name")]
        public string? SchoolName { get; set; }

        [StringLength(500)]
        [Display(Name = "Address")]
        public string? Address { get; set; }

        [StringLength(100)]
        [Display(Name = "City")]
        public string? City { get; set; }

        [StringLength(100)]
        [Display(Name = "State/Province")]
        public string? State { get; set; }

        [StringLength(20)]
        [Display(Name = "Postal Code")]
        public string? PostalCode { get; set; }

        [StringLength(100)]
        [Display(Name = "Country")]
        public string? Country { get; set; }

        [StringLength(20)]
        [Display(Name = "Phone")]
        public string? Phone { get; set; }

        [StringLength(20)]
        [Display(Name = "Fax")]
        public string? Fax { get; set; }

        [StringLength(255)]
        [EmailAddress]
        [Display(Name = "School Email")]
        public string? Email { get; set; }

        [StringLength(255)]
        [Display(Name = "Website")]
        public string? Website { get; set; }

        [StringLength(100)]
        [Display(Name = "Principal Name")]
        public string? PrincipalName { get; set; }

        [StringLength(255)]
        [EmailAddress]
        [Display(Name = "Principal Email")]
        public string? PrincipalEmail { get; set; }

        [StringLength(20)]
        [Display(Name = "Principal Phone")]
        public string? PrincipalPhone { get; set; }

        [StringLength(50)]
        [Display(Name = "Registration Number")]
        public string? RegistrationNumber { get; set; }

        [StringLength(50)]
        [Display(Name = "Tax Number")]
        public string? TaxNumber { get; set; }

        [StringLength(1000)]
        [Display(Name = "School Motto")]
        public string? Motto { get; set; }

        [StringLength(2000)]
        [Display(Name = "School Description")]
        public string? Description { get; set; }

        // Regional Settings
        [Required]
        [StringLength(50)]
        [Display(Name = "Time Zone")]
        public string TimeZone { get; set; } = "UTC";

        [Required]
        [StringLength(10)]
        [Display(Name = "Currency")]
        public string Currency { get; set; } = "USD";
    }
}
