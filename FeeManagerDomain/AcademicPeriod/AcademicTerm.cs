using System;

namespace FeeManagerDomain.AcademicPeriod
{
    public class AcademicTerm
    {
        public AcademicTermId Id { get; set; }
        public int TenantId { get; set; }
        public AcademicYearId AcademicYearId { get; set; }
        public AcademicYear? AcademicYear { get; set; }
        public int TermNumber { get; set; }
        public string TermName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool CurrentTerm { get; set; }
        public string TermFullName { get; set; } = string.Empty;

        public AcademicTerm(AcademicYearId academicYearId, int tenantId, int termNumber, DateTime startDate, DateTime endDate)
        {
            AcademicYearId = academicYearId;
            TenantId = tenantId;
            TermNumber = termNumber;
            
            // Convert DateTime values to UTC for PostgreSQL compatibility
            StartDate = startDate.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(startDate, DateTimeKind.Utc) : startDate.ToUniversalTime();
            EndDate = endDate.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(endDate, DateTimeKind.Utc) : endDate.ToUniversalTime();
            
            TermName = $"Term {termNumber}";
            TermFullName = $"Term {termNumber} ({StartDate.Year})";
            CurrentTerm = true; 
        }

        // EF Core parameterless constructor
        private AcademicTerm() { }

        public static AcademicTerm CreateTerm(AcademicYearId academicYearId, int tenantId, int termNumber, DateTime startDate, DateTime endDate, AcademicYear academicYear)
        {
            // Validate term number is between 1 and 3
            if (termNumber < 1 || termNumber > 3)
            {
                throw new ArgumentOutOfRangeException(nameof(termNumber), "Term number must be between 1 and 3.");
            }

            // Validate start date is before end date
            if (startDate >= endDate)
            {
                throw new ArgumentException("Start date must be before end date.");
            }

            // Convert DateTime values to UTC for PostgreSQL compatibility
            var utcStartDate = startDate.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(startDate, DateTimeKind.Utc) : startDate.ToUniversalTime();
            var utcEndDate = endDate.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(endDate, DateTimeKind.Utc) : endDate.ToUniversalTime();
            
            var newTerm = new AcademicTerm(academicYearId, tenantId, termNumber, utcStartDate, utcEndDate)
            {
                Id = AcademicTermId.New(),
                AcademicYear = academicYear,
                TermFullName = $"{academicYear.YearName}: Term {termNumber}"
            };
            
            return newTerm;
        }
    }
}
