using System;
using System.Collections.Generic;
using FeeManagerDomain.AcademicPeriod.Events;
using FeeManagerDomain.Common;
using FeeManagerDomain.Common.Events;

namespace FeeManagerDomain.AcademicPeriod
{
    public class AcademicYear : IAggregateRoot
    {
        private readonly List<IDomainEvent> _domainEvents = new();
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
        public void ClearDomainEvents() => _domainEvents.Clear();
        protected void AddDomainEvent(IDomainEvent @event) => _domainEvents.Add(@event);

        public AcademicYearId Id { get; set; }
        public int TenantId { get; set; }
        public string YearName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool CurrentYear { get; set; }
        public ICollection<AcademicTerm> Terms { get; set; } = new List<AcademicTerm>();

        public AcademicYear()
        {
            YearName = string.Empty;
            CurrentYear = true;
        }

        public AcademicTerm NewAcademicTerm(int termNumber, DateTime startDate, DateTime endDate)
        {
            if (!CurrentYear)
            {
                throw new InvalidOperationException("This academic year is not current year");
            }

            ValidateTermDates(startDate, endDate, termNumber);
            
            var newTerm = AcademicTerm.CreateTerm(this.Id, this.TenantId, termNumber, startDate, endDate, this);
            Terms.Add(newTerm);
            AddDomainEvent(new AcademicTermCreatedEvent(newTerm.Id, this.Id, termNumber, this.TenantId));
            return newTerm;
        }

        public void UpdateTermDates(AcademicTermId termId, DateTime termStartDate, DateTime termEndDate)
        {
            var term = Terms.FirstOrDefault(t => t.Id == termId)
                ?? throw new InvalidOperationException("Term not found in this academic year.");

            ValidateTermDates(termStartDate, termEndDate, term.TermNumber);
           
            term.StartDate = termStartDate.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(termStartDate, DateTimeKind.Utc)
                : termStartDate.ToUniversalTime();
            term.EndDate = termEndDate.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(termEndDate, DateTimeKind.Utc)
                : termEndDate.ToUniversalTime();
        }

        public static AcademicYear NewAcademicYear(string yearName, DateTime startDate, DateTime endDate, int tenantId)
        {
            return new AcademicYear
            {
                Id = AcademicYearId.New(),
                TenantId = tenantId,
                YearName = yearName,
                StartDate = startDate.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(startDate, DateTimeKind.Utc) : startDate.ToUniversalTime(),
                EndDate = endDate.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(endDate, DateTimeKind.Utc) : endDate.ToUniversalTime(),
                CurrentYear = true
            };
        }

        // Check that the new term's dates are within the academic year's date range and newer terms' dates are not before the existing term's dates

        private void ValidateTermDates(DateTime termStartDate, DateTime termEndDate, int termNumber)
        {
            if (termStartDate < StartDate || termEndDate > EndDate)
            {
                throw new InvalidOperationException("The term's dates must be within the academic year's date range.");
            }

            if (termStartDate >= termEndDate)
            {
                throw new InvalidOperationException("The term's start date must be before the end date.");
            }

            foreach (var existingTerm in Terms.Where(t => t.TermNumber != termNumber))
            {
                if (existingTerm.TermNumber < termNumber)
                {
                    if (termStartDate <= existingTerm.EndDate)
                    {
                        throw new InvalidOperationException(
                            $"The term's start date cannot be before the end date of existing previous term {existingTerm.TermNumber}.");
                    }
                }
                else
                {
                    if (termEndDate >= existingTerm.StartDate)
                    {
                        throw new InvalidOperationException(
                            $"The term's end date cannot be after existing term number {existingTerm.TermNumber}'s start date.");
                    }
                }
            }
        }
    }
}
