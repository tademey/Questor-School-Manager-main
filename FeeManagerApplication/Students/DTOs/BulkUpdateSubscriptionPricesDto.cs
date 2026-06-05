using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.Students.DTOs
{
    public class BulkUpdateSubscriptionPricesDto
    {
        [Required]
        public int ServiceId { get; set; }
        
        [Required]
        public List<int> SubscriptionIds { get; set; } = new List<int>();
        
        public decimal NewPrice { get; set; }
        
        public string? Notes { get; set; }
    }
}
