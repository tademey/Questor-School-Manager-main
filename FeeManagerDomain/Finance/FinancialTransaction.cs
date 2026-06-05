using System;
using System.ComponentModel.DataAnnotations;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Grades;

namespace FeeManagerDomain.Finance
{
    public enum TransactionStatus
    {
        Pending   = 1,
        Completed = 2,
        Failed    = 3,
        Cancelled = 4
    }

    /// <summary>
    /// Immutable ledger entry. Represents every financial action that affects a student's obligation.
    /// Positive Amount = debit (student owes more).
    /// Negative Amount = credit (student owes less).
    /// Append-only: entries are never updated or deleted; corrections are new counter-entries.
    /// </summary>
    public class FinancialTransaction
    {
        public FinancialTransactionId Id { get; private set; }

        [Required]
        public int TenantId { get; private set; }

        public StudentAccountId StudentAccountId { get; private set; }

        [Required]
        [MaxLength(100)]
        public string StudentName { get; private set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string StudentNumber { get; private set; } = string.Empty;

        public GradeId? GradeId { get; private set; }

        [Required]
        public AcademicTermId AcademicTermId { get; private set; }

        [Required]
        public TransactionType TransactionType { get; private set; }

        [Required]
        [MaxLength(500)]
        public string Description { get; private set; } = string.Empty;

        /// <summary>
        /// Signed amount. Positive = debit (increases obligation); negative = credit (reduces obligation).
        /// </summary>
        [Required]
        public Money Amount { get; private set; }

        /// <summary>
        /// Only set for payment-related transaction types (PaymentReceived).
        /// Null for bill assignments, waivers, refunds, etc.
        /// </summary>
        public PaymentMode? PaymentMode { get; private set; }

        [Required]
        public TransactionStatus Status { get; private set; }

        [MaxLength(200)]
        public string? ReferenceNumber { get; private set; }

        [MaxLength(1000)]
        public string? Notes { get; private set; }

        public DateTime TransactionDate { get; private set; }
        public DateTime CreatedDate { get; private set; }

        // Private constructor for EF Core
        private FinancialTransaction() { }

        private FinancialTransaction(
            int tenantId,
            StudentAccountId studentAccountId,
            string studentName,
            string studentNumber,
            GradeId? gradeId,
            AcademicTermId academicTermId,
            TransactionType transactionType,
            string description,
            Money amount,
            PaymentMode? paymentMode,
            string? referenceNumber,
            string? notes)
        {
            Id                = FinancialTransactionId.New();
            TenantId          = tenantId > 0 ? tenantId : throw new ArgumentException("TenantId must be positive", nameof(tenantId));
            StudentAccountId  = studentAccountId != default ? studentAccountId : throw new ArgumentException("StudentAccountId must be valid", nameof(studentAccountId));
            StudentName       = studentName?.Trim() ?? throw new ArgumentNullException(nameof(studentName));
            StudentNumber     = studentNumber?.Trim() ?? throw new ArgumentNullException(nameof(studentNumber));
            GradeId           = gradeId;
            AcademicTermId    = academicTermId;
            TransactionType   = transactionType;
            Description       = description?.Trim() ?? throw new ArgumentNullException(nameof(description));
            Amount            = amount ?? throw new ArgumentNullException(nameof(amount));
            PaymentMode       = paymentMode;
            Status            = TransactionStatus.Completed;
            ReferenceNumber   = referenceNumber?.Trim();
            Notes             = notes?.Trim();
            TransactionDate   = DateTime.UtcNow;
            CreatedDate       = DateTime.UtcNow;
        }

        /// <summary>
        /// General factory used by all event handlers.
        /// </summary>
        public static FinancialTransaction Create(
            int tenantId,
            StudentAccountId studentAccountId,
            string studentName,
            string studentNumber,
            GradeId? gradeId,
            AcademicTermId academicTermId,
            TransactionType transactionType,
            string description,
            Money amount,
            PaymentMode? paymentMode = null,
            string? referenceNumber = null,
            string? notes = null)
        {
            if (tenantId <= 0)
                throw new ArgumentException("Tenant ID must be greater than zero", nameof(tenantId));
            if (studentAccountId == default)
                throw new ArgumentException("Student account ID must be valid", nameof(studentAccountId));
            if (string.IsNullOrWhiteSpace(studentName))
                throw new ArgumentException("Student name cannot be empty", nameof(studentName));
            if (string.IsNullOrWhiteSpace(studentNumber))
                throw new ArgumentException("Student number cannot be empty", nameof(studentNumber));
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description cannot be empty", nameof(description));
            if (academicTermId == default)
                throw new ArgumentException("Academic term ID must be valid", nameof(academicTermId));

            return new FinancialTransaction(tenantId, studentAccountId, studentName, studentNumber,
                gradeId, academicTermId, transactionType, description, amount, paymentMode, referenceNumber, notes);
        }

        /// <summary>
        /// Convenience overload retained for backward compatibility with existing payment handlers.
        /// </summary>
        public static FinancialTransaction CreatePayment(
            int tenantId,
            StudentAccountId studentAccountId,
            string studentName,
            string studentNumber,
            GradeId? gradeId,
            AcademicTermId academicTermId,
            string description,
            Money amount,
            PaymentMode paymentMode,
            string? referenceNumber = null,
            string? notes = null)
            => Create(tenantId, studentAccountId, studentName, studentNumber, gradeId, academicTermId,
                TransactionType.PaymentReceived, description, amount, paymentMode, referenceNumber, notes);
    }
}
