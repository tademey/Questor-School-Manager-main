using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using FeeManagerDomain.Tenancy;

namespace FeeManagerDomain.Identity
{
    public class ApplicationUser : IdentityUser<int>
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
        
        public string FullName => $"{LastName} {FirstName}";
        
        [MaxLength(20)]
        public string? EmployeeNumber { get; set; }
        
        public int? TenantId { get; set; }  // Nullable for SuperAdmin users
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? LastLoginDate { get; set; }
        
        // Navigation properties
        public virtual Tenant? Tenant { get; set; }
        public virtual ICollection<ApplicationUserRole> UserRoles { get; set; } = new List<ApplicationUserRole>();
    }
}
