using FeeManagerDomain.Common.Events;
using MediatR;

namespace FeeManagerDomain.AcademicPeriod.Events
{
    /// <summary>
    /// Raised when a new academic term is created via AcademicYear.NewAcademicTerm().
    /// Handled by AcademicTermCreatedEventHandler to create BillPaymentLines for all active students.
    /// </summary>
    public class AcademicTermCreatedEvent : DomainEvent, INotification
    {
        public AcademicTermId TermId { get; }
        public AcademicYearId AcademicYearId { get; }
        public int TermNumber { get; }
        public int TenantId { get; }

        public AcademicTermCreatedEvent(
            AcademicTermId termId,
            AcademicYearId academicYearId,
            int termNumber,
            int tenantId)
        {
            TermId = termId;
            AcademicYearId = academicYearId;
            TermNumber = termNumber;
            TenantId = tenantId;
        }
    }
}
