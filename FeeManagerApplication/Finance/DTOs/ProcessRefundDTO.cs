using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.Finance.DTOs
{
    public class ProcessRefundDTO
    {
        [Required]
        [StringLength(20)]
        [Display(Name = "Student Number")]
        public string StudentNumber { get; set; } = string.Empty;
        
        [Required]
        [Range(0.01, 999999.99, ErrorMessage = "Refund amount must be greater than 0")]
        [Display(Name = "Refund Amount")]
        public decimal Amount { get; set; }
        
        [Required]
        [StringLength(500)]
        [Display(Name = "Refund Reason")]
        public string Description { get; set; } = string.Empty;
        
        [Display(Name = "Student Name")]
        public string StudentName { get; set; } = string.Empty;
    }
}
