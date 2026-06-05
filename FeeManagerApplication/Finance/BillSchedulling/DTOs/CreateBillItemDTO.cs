using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.Finance.BillSchedulling.DTOs
{
    public class CreateBillItemDTO
    {
        [Required]
        [MaxLength(20)]
        public string BillCode { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string BillName { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? BillDescription { get; set; }

        [Range(0, int.MaxValue)]
        public int AllocationPriority { get; set; } = 0;
    }
}
