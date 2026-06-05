using FeeManagerDomain.Common;
using FeeManagerDomain.Common.Events;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance.Events;
using FeeManagerDomain.Students;

namespace FeeManagerDomain.Finance
{
    /// <summary>
    /// Student account aggregate root.
    /// Owns: Balance (stored field), IsActive flag, account-level events.
    /// Does NOT own BillPaymentLines — those are a separate aggregate loaded via IBillPaymentLineRepository.
    /// Does NOT own FeeWaivers — waivers are per-bill children of BillPaymentLine.
    /// </summary>
    public class StudentAccount : IAggregateRoot
    {
        // --- IAggregateRoot ---
        private readonly List<IDomainEvent> _domainEvents = new();
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
        public void ClearDomainEvents() => _domainEvents.Clear();
        private void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

        // --- Identity ---
        public StudentAccountId Id { get; private set; }
        public int TenantId { get; private set; }
        public StudentId StudentId { get; private set; }
        public StudentNumber StudentNumber { get; private set; }

        // --- State ---
        /// <summary>
        /// Stored balance. Positive = money owed; negative = credit.
        /// Only mutated via AdjustBalance(delta).
        /// </summary>
        public Money Balance { get; private set; }
        public DateTime CreatedDate { get; private set; }
        public DateTime? LastTransactionDate { get; private set; }
        public bool IsActive { get; private set; }

        // --- Navigation ---
        public virtual Student? Student { get; private set; }

        // --- EF Core constructor ---
        private StudentAccount()
        {
            Balance = Money.Zero();
            IsActive = true;
            CreatedDate = DateTime.UtcNow;
        }

        // --- Factory ---
        public static StudentAccount CreateAccount(Student student)
        {
            if (student == null) throw new ArgumentNullException(nameof(student));
            if (student.Id == default) throw new ArgumentException("Student ID must be valid", nameof(student));

            var account = new StudentAccount
            {
                Id = StudentAccountId.New(),
                TenantId = student.TenantId,
                StudentId = student.Id,
                StudentNumber = student.StudentNumber,
                Student = student,
                Balance = Money.Zero(),
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };
            account.AddDomainEvent(new StudentAccountCreatedEvent(account.Id, account.StudentNumber, account.Balance));

            return account;
        }

        // --- Domain Methods ---

        /// <summary>
        /// Adjusts the stored balance by delta.
        ///   +delta → increases debt (bill assigned)
        ///   -delta → reduces debt  (payment received or waiver applied)
        /// Called by command handlers after operating on BillPaymentLine.
        /// </summary>
        public void AdjustBalance(Money delta)
        {
            Balance = Balance.Add(delta);
            LastTransactionDate = DateTime.UtcNow;
        }

        public void Activate(string reason = "Account reactivated")
        {
            if (IsActive) return;
            IsActive = true;
            LastTransactionDate = DateTime.UtcNow;
            AddDomainEvent(new StudentAccountStatusChangedEvent(Id, StudentNumber, true, reason));
        }

        public void Deactivate(string reason = "Account deactivated")
        {
            if (!IsActive) return;
            IsActive = false;
            LastTransactionDate = DateTime.UtcNow;
            AddDomainEvent(new StudentAccountStatusChangedEvent(Id, StudentNumber, false, reason));
        }

        private void EnsureActive()
        {
            if (!IsActive)
                throw new InvalidOperationException("Cannot perform transactions on an inactive account");
        }
    }
}

