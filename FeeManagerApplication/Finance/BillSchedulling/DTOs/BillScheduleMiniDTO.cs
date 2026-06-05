using System;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.Finance.BillSchedulling.DTOs
{
    /// <summary>
    /// Mini DTO for bill schedule items in the temporary grid
    /// </summary>
    public class BillScheduleMiniDTO
    {
        [Required]
        public Guid BillItemId { get; set; }
        
        [Required]
        [MaxLength(10)]
        public string BillCode { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string BillName { get; set; } = string.Empty;
        
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero")]
        public decimal Amount { get; set; }
        
        [MaxLength(500)]
        public string? Description { get; set; }
        
        public int AllocationPriority { get; set; }
    }
}
