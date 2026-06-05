using System;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.Finance.BillSchedulling.DTOs
{
    public class BillItemDTO
    {
        public Guid Id { get; set; }
        public int TenantId { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string BillCode { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string BillName { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? BillDescription { get; set; }
        
        public int AllocationPriority { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        public DateTime UpdatedAt { get; set; }
    }
}
