using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.Finance.BillSchedulling.DTOs
{
    public class UpdateBillScheduleDTO
    {
        [Required]
        public Guid Id { get; set; }
        
        [Required]
        public Guid BillItemId { get; set; }
        
        [Required]
        public Guid GradeId { get; set; }
        
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero")]
        public decimal Amount { get; set; }
        
        [Required]
        public Guid AcademicTermId { get; set; }
        
        [MaxLength(500)]
        public string? Description { get; set; }
    }
}
