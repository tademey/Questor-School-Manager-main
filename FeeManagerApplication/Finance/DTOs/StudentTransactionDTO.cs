using System;

namespace FeeManagerApplication.Finance.DTOs
{
    public class StudentTransactionDTO
    {
        public string AcademicPeriod { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // "Bill", "Payment", "Refund", or "Waiver"
        public string Narrative { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal RunningBalance { get; set; }
        public DateTime Date { get; set; }
        public bool ShowAction { get; set; } // Only true for payments
        public string? PaymentReference {get; set;}
        public Guid? PaymentId { get; set; } // For payment receipt printing
        public Guid? BillId { get; set; } // For bill reference
        public Guid? RefundId { get; set; } // For refund reference
        public Guid? FeeWaiverId { get; set; } // For fee waiver reference
    }
}
