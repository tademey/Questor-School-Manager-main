namespace FeeManagerApplication.AcademicPeriod.DTOs
{
    public class AcademicTermDTO
    {
        public Guid Id { get; set; }
        public Guid AcademicYearId { get; set; }
        public string YearName { get; set; } = string.Empty;
        public int TermNumber { get; set; }
        public string TermName { get; set; } = string.Empty;
        public string TermFullName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool CurrentTerm { get; set; }
        public int TenantId { get; set; }
    }
}
