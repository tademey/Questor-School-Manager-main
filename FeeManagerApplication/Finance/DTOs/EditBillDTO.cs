using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.Finance.DTOs
{
    public class EditBillDTO
    {
        public Guid BillId { get; set; }
        public Guid BillPaymentLineId { get; set; }

        [Required]
        public string StudentNumber { get; set; } = string.Empty;
        
        [Required]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        public Guid? ServiceSubscriptionId { get; set; }
        public List<WaiverInfoDTO> Waivers { get; set; } = new List<WaiverInfoDTO>();
    }
}
