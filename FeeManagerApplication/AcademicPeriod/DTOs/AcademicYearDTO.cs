namespace FeeManagerApplication.AcademicPeriod.DTOs
{
    public class AcademicYearDTO
    {
        public Guid Id { get; set; }
        public string YearName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool CurrentYear { get; set; }
        public int TenantId { get; set; }
        public IReadOnlyList<AcademicTermDTO> Terms { get; set; } = new List<AcademicTermDTO>();
    }
}
