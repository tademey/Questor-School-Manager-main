using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Identity
{
    public class ApplicationRole : IdentityRole<int>
    {
        [MaxLength(500)]
        public string? Description { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        
        // Navigation property for users
        public virtual ICollection<ApplicationUserRole> UserRoles { get; set; } = new List<ApplicationUserRole>();
    }
}
