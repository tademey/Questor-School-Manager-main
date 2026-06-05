using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.Finance.BillSchedulling.DTOs
{
    public class CreateBillScheduleDTO
    {
        [Required]
        public int BillItemId { get; set; }
        
        [Required]
        public int GradeId { get; set; }
        
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero")]
        public decimal Amount { get; set; }
        
        [Required]
        public int AcademicTermId { get; set; }
        
        [MaxLength(500)]
        public string? Description { get; set; }
    }
}
