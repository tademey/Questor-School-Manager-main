using System;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.Finance.DTOs
{
    public class MakePaymentDTO
    {
        [Required]
        [StringLength(20)]
        public string StudentNumber { get; set; } = string.Empty;
        
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero")]
        public decimal Amount { get; set; }
        
        [Required]
        [StringLength(50)]
        public string PaymentMode { get; set; } = string.Empty;
    }
}
