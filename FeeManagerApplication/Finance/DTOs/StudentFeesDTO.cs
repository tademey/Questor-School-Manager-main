using System;
using System.Collections.Generic;

namespace FeeManagerApplication.Finance.DTOs
{
    public class StudentFeesDTO
    {
        public string StudentNumber { get; set; } = string.Empty;
        public string StudentFullName { get; set; } = string.Empty;
        public string GradeName { get; set; } = string.Empty;
        public Guid CurrentTermId { get; set; }
        public string CurrentTermName { get; set; } = string.Empty;
        
        // Current term fees
        public List<FeeItemDTO> CurrentTermFees { get; set; } = new List<FeeItemDTO>();
        public decimal CurrentTermTotalFees { get; set; }
        public decimal CurrentTermTotalPaid { get; set; }
        public decimal CurrentTermBalance { get; set; }
        
        // Previous term arrears
        public decimal PreviousTermArrears { get; set; }
        
        // Overall totals
        public decimal TotalOutstanding { get; set; }
        public decimal TotalWaived { get; set; }
        public decimal TotalOutstandingAfterWaiver { get; set; }
        
        // Filter data
        public List<TermOptionDTO> AvailableTerms { get; set; } = new List<TermOptionDTO>();
        public Guid SelectedTermId { get; set; }
        
        // Transaction history
        public List<StudentTransactionDTO> Transactions { get; set; } = new List<StudentTransactionDTO>();
    }

    public class FeeItemDTO
    {
        public Guid BillId { get; set; }
        public Guid BillPaymentLineId { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal WaivedAmount { get; set; }
        public DateTime DateAssigned { get; set; }
        public string TermName { get; set; } = string.Empty;
        public Guid? ServiceSubscriptionId { get; set; }
    }

    public class TermOptionDTO
    {
        public Guid TermId { get; set; }
        public string TermName { get; set; } = string.Empty;
        public string AcademicYearName { get; set; } = string.Empty;
        public bool IsCurrent { get; set; }
        public DateTime StartDate { get; set; }
    }
}
