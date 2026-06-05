using System.ComponentModel.DataAnnotations;
using FeeManagerDomain.Finance;

namespace FeeManagerApplication.Finance.DTOs
{
    public class UpdateWaiverDTO
    {
        public Guid BillId { get; set; }
        public Guid WaiverId { get; set; }
        public Guid BillPaymentLineId { get; set; }

        [Required]
        public string StudentNumber { get; set; } = string.Empty;

        public WaiverType WaiverType { get; set; }
        public WaiverBasis WaiverBasis { get; set; }

        [Required]
        public string Reason { get; set; } = string.Empty;

        public decimal? FixedAmount { get; set; }
        public decimal? Percentage { get; set; }
    }
}
