using System;
using System.Collections.Generic;

namespace FeeManagerApplication.Finance.DTOs
{
    public class BillPaymentLineDTO
    {
        public Guid Id { get; set; }
        public Guid StudentAccountId { get; set; }
        public Guid TermId { get; set; }
        public string TermName { get; set; } = string.Empty;
        public decimal TotalBill { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalRefunds { get; set; }
        public decimal Balance { get; set; }
        public decimal RunningBalance { get; set; }
        public decimal CarryForward { get; set; }
        public decimal TotalWaived { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsCurrent { get; set; }
        public int PaymentsCount { get; set; }
        public int RefundsCount { get; set; }
        public List<BillDTO> Bills { get; set; } = new List<BillDTO>();
        public List<RefundDTO> Refunds { get; set; } = new List<RefundDTO>();
    }

    public class BillDTO
    {
        public Guid Id { get; set; }
        public Guid BillPaymentLineId { get; set; }
        public string Description { get; set; } = string.Empty;
        /// <summary>Original gross amount before any waivers.</summary>
        public decimal Amount { get; set; }
        public decimal OriginalAmount { get; set; }
        public decimal WaivedAmount { get; set; }
        public decimal NetAmount => OriginalAmount - WaivedAmount;
        public DateTime CreatedDate { get; set; }
        public Guid? ServiceSubscriptionId { get; set; }
        public List<WaiverInfoDTO> FeeWaivers { get; set; } = new List<WaiverInfoDTO>();
    }

    public class WaiverInfoDTO
    {
        public Guid Id { get; set; }
        public string WaiverTypeName { get; set; } = string.Empty;
        public int WaiverTypeValue { get; set; }
        public string BasisName { get; set; } = string.Empty;
        public int BasisValue { get; set; }
        public decimal? FixedAmount { get; set; }
        public decimal? Percentage { get; set; }
        public decimal EffectiveAmount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }

    public class RefundDTO
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
