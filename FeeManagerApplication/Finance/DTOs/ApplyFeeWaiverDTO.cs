using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.Finance.DTOs
{
    public class ApplyFeeWaiverDTO
    {
        [Required]
        public string StudentNumber { get; set; } = string.Empty;

        public decimal? Percentage { get; set; }
        public decimal? Amount { get; set; }

        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;

        public int? AcademicTermId { get; set; }
    }
}
