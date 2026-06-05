using System.ComponentModel.DataAnnotations;

namespace FeeManagerWeb.Models
{
    public class TenantUserViewModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
        
        public string FullName => $"{FirstName} {LastName}".Trim();
        public bool IsTenantAdmin => Roles.Contains("TenantAdmin") || Roles.Contains("Manager");
    }

    public class ManageTenantUsersViewModel
    {
        public int TenantId { get; set; }
        public string TenantName { get; set; } = string.Empty;
        public List<TenantUserViewModel> Users { get; set; } = new List<TenantUserViewModel>();
        
        public int TotalUsers => Users.Count;
        public int ActiveUsers => Users.Count(u => u.IsActive);
        public int AdminUsers => Users.Count(u => u.IsTenantAdmin);
    }
}