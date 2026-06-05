using System;
using System.Collections.Generic;

namespace FeeManagerApplication.Finance.DTOs
{
    public class StudentAccountDTO
    {
        public Guid ID { get; set; }
        public Guid StudentID { get; set; }
        public string StudentNumber { get; set; } = string.Empty;
        public string StudentFirstName { get; set; } = string.Empty;
        public string StudentLastName { get; set; } = string.Empty;
        public string StudentFullName => $"{StudentLastName} {StudentFirstName}";
        public decimal Balance { get; set; }
        public decimal RunningBalance { get; set; } // Actual account balance regardless of term
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
        public int BillPaymentLinesCount { get; set; }
        public decimal TotalBilled { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalRefunds { get; set; }
        public decimal TotalWaived { get; set; }
        public decimal TotalOutstandingAfterWaiver { get; set; }
        
        // Grade and Level information for filtering
        public Guid? GradeID { get; set; }
        public string GradeName { get; set; } = string.Empty;
        public Guid? LevelID { get; set; }
        public string LevelName { get; set; } = string.Empty;
    }
}
