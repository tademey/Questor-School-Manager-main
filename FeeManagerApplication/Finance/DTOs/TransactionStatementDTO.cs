namespace FeeManagerApplication.Finance.DTOs
{
    public class TransactionStatementDTO
    {
        public string StudentNumber { get; set; } = string.Empty;
        public string StudentFullName { get; set; } = string.Empty;
        public string GradeName { get; set; } = string.Empty;
        public string SchoolName { get; set; } = string.Empty;
        public string SchoolAddress { get; set; } = string.Empty;
        public string SchoolPhone { get; set; } = string.Empty;
        public string SchoolEmail { get; set; } = string.Empty;
        public string TermName { get; set; } = string.Empty;
        public bool AllTerms { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal ClosingBalance { get; set; }
        public Guid? SelectedTermId { get; set; }
        public List<TermOptionDTO> AvailableTerms { get; set; } = new();
        public List<TransactionStatementLineDTO> Transactions { get; set; } = new();
        public DateTime GeneratedDate { get; set; } = DateTime.UtcNow;
        public string IssuedBy { get; set; } = string.Empty;
    }

    public class TransactionStatementLineDTO
    {
        public DateTime Date { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public string Narration { get; set; } = string.Empty;
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public decimal RunningBalance { get; set; }
        public string? PaymentMode { get; set; }
    }
}
