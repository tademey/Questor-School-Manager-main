using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Common.Events;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance.BillSchedulling;
using FeeManagerDomain.Finance.Events;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Finance
{
    /// <summary>
    /// BillPaymentLine aggregate root.
    /// Owns Bills, Payments, and Refunds for a specific student account + term combination.
    /// Domain events (PaymentReceivedEvent, RefundProcessedEvent) are raised here and dispatched
    /// via FeeManagerDbContext after SaveChangesAsync.
    /// </summary>
    public class BillPaymentLine : IAggregateRoot
    {
        // --- IAggregateRoot ---
        private readonly List<IDomainEvent> _domainEvents = new();
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
        public void ClearDomainEvents() => _domainEvents.Clear();
        private void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

        // --- Identity ---
        public BillPaymentLineId Id { get; private set; }
        public int TenantId { get; private set; }

        [Required]
        public StudentAccountId StudentAccountId { get; private set; }

        [Required]
        public AcademicTermId TermId { get; private set; }

        // --- Totals ---
        public bool IsCurrent { get; private set; } = true;
        public decimal TotalBill { get; private set; } = 0.00m;
        public decimal TotalPaid { get; private set; } = 0.00m;
        public decimal TotalRefunds { get; private set; } = 0.00m;
        public decimal CarryForward { get; private set; } = 0.00m;
        public decimal Balance => TotalBill - TotalPaid + TotalRefunds + CarryForward;
        public DateTime CreatedDate { get; private set; }

        // --- Child collections ---
        public virtual ICollection<Payment> Payments { get; private set; } = new List<Payment>();
        public virtual ICollection<Bill> Bills { get; private set; } = new List<Bill>();
        public virtual ICollection<Refund> Refunds { get; private set; } = new List<Refund>();
        public virtual ICollection<BalanceCarryForward> CarryForwards { get; private set; } = new List<BalanceCarryForward>();

        // --- EF Core constructor ---
        private BillPaymentLine() { }

        // --- Private constructor ---
        private BillPaymentLine(int tenantId, StudentAccountId studentAccountId, AcademicTermId termId)
        {
            TenantId = tenantId;
            StudentAccountId = studentAccountId;
            TermId = termId;
            CreatedDate = DateTime.UtcNow;
            IsCurrent = true;
        }

        // --- Factory ---
        public static BillPaymentLine CreateBillPaymentLine(int tenantId, StudentAccountId studentAccountId, AcademicTermId termId)
        {
            if (tenantId <= 0) throw new ArgumentException("TenantId must be positive", nameof(tenantId));
            if (studentAccountId == default) throw new ArgumentException("Student account ID must be valid", nameof(studentAccountId));
            if (termId == default) throw new ArgumentException("Term ID must be valid", nameof(termId));

            var bpl = new BillPaymentLine(tenantId, studentAccountId, termId);
            bpl.Id = BillPaymentLineId.New();
            return bpl;
        }

        // --- Domain Methods ---

        // ---Bill related methods ---

        /// <summary>
        /// Adds a bill to this line. Raises BillAddedEvent for ledger recording.
        /// </summary>
        public Bill AddBill(int tenantId, string description, decimal amount, AcademicTermId academicTermId, int allocationPriority = 0, Guid? serviceSubscriptionId = null, BillScheduleId? billScheduleId = null)
        {
            if (!IsCurrent)
                throw new InvalidOperationException("Cannot add bills to a non-current bill payment line");

            // Prefer schedule-ID check when available; fall back to description for custom bills
            if (billScheduleId.HasValue)
            {
                if (Bills.Any(b => b.BillScheduleId == billScheduleId && b.AcademicTermId == academicTermId))
                    throw new InvalidOperationException(
                        $"A bill from schedule '{billScheduleId}' already exists for this term");
            }
            else
            {
                var duplicate = Bills.FirstOrDefault(b =>
                    string.Equals(b.Description, description.Trim(), StringComparison.OrdinalIgnoreCase)
                    && b.AcademicTermId == academicTermId);
                if (duplicate != null)
                    throw new InvalidOperationException(
                        $"A bill with description '{description}' already exists for this term");
            }

            var bill = Bill.AddBill(tenantId, Id, description, amount, academicTermId, allocationPriority, serviceSubscriptionId, billScheduleId);
            Bills.Add(bill);
            RecalculateTotals();

            AddDomainEvent(new BillAddedEvent(TenantId, StudentAccountId, academicTermId, Money.Create(amount), description, serviceSubscriptionId));

            return bill;
        }

        /// <summary>
        /// Updates bill amount. Raises BillAmountChangedEvent for ledger recording.
        /// </summary>
        public void UpdateBill(BillId billId, string description, decimal amount)
        {
            var bill = Bills.FirstOrDefault(b => b.Id == billId)
                ?? throw new InvalidOperationException($"Bill with ID {billId} not found");
            if (amount <= 0) throw new ArgumentException("Bill amount must be positive", nameof(amount));
            if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description is required", nameof(description));

            var duplicate = Bills.FirstOrDefault(b =>
                b.Id != billId &&
                string.Equals(b.Description, description, StringComparison.OrdinalIgnoreCase) &&
                b.AcademicTermId == bill.AcademicTermId);
            if (duplicate != null)
                throw new InvalidOperationException($"Another bill with description '{description}' already exists for this term");

            var oldAmount = bill.OriginalAmount;
            var termId = bill.AcademicTermId;
            bill.UpdateAmount(amount);
            RecalculateTotals();

            var delta = amount - oldAmount;
            AddDomainEvent(new BillAmountChangedEvent(
                TenantId, StudentAccountId, termId,
                Money.Create(delta), description,
                Money.Create(oldAmount), Money.Create(amount), bill.IsServiceBill));
        }

        /// <summary>
        /// Removes a bill. Raises BillRemovedEvent for ledger recording.
        /// </summary>
        public void RemoveBill(BillId billId)
        {
            var bill = Bills.FirstOrDefault(b => b.Id == billId)
                ?? throw new InvalidOperationException($"Bill with ID {billId} not found");

            var isServiceBill = bill.IsServiceBill;
            var removedAmount = bill.NetAmount;
            var removedDescription = bill.Description;
            var removedTermId = bill.AcademicTermId;
            Bills.Remove(bill);
            RecalculateTotals();

            AddDomainEvent(new BillRemovedEvent(TenantId, StudentAccountId, removedTermId, Money.Create(removedAmount), removedDescription, isServiceBill));
        }

        /// <summary>
        /// Finds and removes the bill linked to a service subscription.
        /// Returns (true, netAmount) if found and removed, (false, 0) if no such bill exists.
        /// </summary>
        public (bool Removed, decimal Amount) TryRemoveBillForSubscription(Guid subscriptionId)
        {
            var bill = Bills.FirstOrDefault(b => b.ServiceSubscriptionId == subscriptionId);
            if (bill == null) return (false, 0m);
            var amount = bill.NetAmount;
            Bills.Remove(bill);
            RecalculateTotals();
            return (true, amount);
        }

        /// <summary>
        /// Applies a fee waiver to a specific bill within this line.
        /// Raises FeeWaiverAppliedEvent for ledger recording.
        /// </summary>
        public void ApplyWaiverToBill(BillId billId, int tenantId, WaiverType waiverType, WaiverBasis waiverBasis,
            string reason, decimal? fixedAmount = null, decimal? percentage = null)
        {
            var bill = Bills.FirstOrDefault(b => b.Id == billId)
                ?? throw new InvalidOperationException($"Bill {billId} not found in this BillPaymentLine");
            if (bill.IsServiceBill)
                throw new InvalidOperationException("Cannot apply a waiver to a service subscription bill. Service bills are managed through their subscription.");
            var waivedBefore = bill.WaivedAmount;
            bill.ApplyWaiver(waiverType, waiverBasis, fixedAmount, percentage, reason);
            var effectiveWaiver = bill.WaivedAmount - waivedBefore;
            RecalculateTotals();

            AddDomainEvent(new FeeWaiverAppliedEvent(
                TenantId, StudentAccountId,
                Money.Create(-effectiveWaiver),
                reason,
                bill.AcademicTermId,
                bill.Description));
        }

        /// <summary>
        /// Removes a fee waiver from a bill within this line. Raises FeeWaiverRemovedEvent for ledger recording.
        /// </summary>
        public void RemoveWaiverFromBill(BillId billId, FeeWaiverId waiverId)
        {
            var bill = Bills.FirstOrDefault(b => b.Id == billId)
                ?? throw new InvalidOperationException($"Bill {billId} not found in this BillPaymentLine");
            var waiver = bill.FeeWaivers.FirstOrDefault(w => w.Id == waiverId)
                ?? throw new InvalidOperationException($"Waiver {waiverId} not found on bill {billId}");
            var reversedAmount = waiver.EffectiveWaiverAmount;
            var waiverReason = waiver.Reason;
            var billTermId = bill.AcademicTermId;
            bill.RemoveWaiver(waiverId);
            RecalculateTotals();

            AddDomainEvent(new FeeWaiverRemovedEvent(TenantId, StudentAccountId, billTermId, Money.Create(reversedAmount), waiverReason ?? "Waiver removed"));
        }

        /// <summary>
        /// Updates a fee waiver on a bill within this line. Raises FeeWaiverUpdatedEvent for ledger recording.
        /// </summary>
        public void UpdateWaiverOnBill(BillId billId, FeeWaiverId waiverId, WaiverType waiverType,
            WaiverBasis waiverBasis, string reason, decimal? fixedAmount = null, decimal? percentage = null)
        {
            var bill = Bills.FirstOrDefault(b => b.Id == billId)
                ?? throw new InvalidOperationException($"Bill {billId} not found in this BillPaymentLine");
            var waiver = bill.FeeWaivers.FirstOrDefault(w => w.Id == waiverId)
                ?? throw new InvalidOperationException($"Waiver {waiverId} not found on bill {billId}");
            var oldEffective = waiver.EffectiveWaiverAmount;
            var billTermId = bill.AcademicTermId;
            bill.UpdateWaiver(waiverId, waiverType, waiverBasis, reason, fixedAmount, percentage);
            var newEffective = waiver.EffectiveWaiverAmount;
            RecalculateTotals();

            // delta = oldEffective - newEffective: negative if waiver grew (more credit), positive if waiver shrank (less credit)
            var delta = oldEffective - newEffective;
            AddDomainEvent(new FeeWaiverUpdatedEvent(TenantId, StudentAccountId, billTermId, Money.Create(delta), reason));
        }


        // --- Payment related methods ---

        /// <summary>
        /// Records a payment. Raises PaymentReceivedEvent so the event handler can create the ledger entry.
        /// The studentNumber parameter is needed for the domain event.
        /// </summary>
        public Payment AddPayment(int tenantId, decimal amount, PaymentMode paymentMode, 
        string reference, StudentNumber studentNumber)
        {
            if (amount <= 0) throw new ArgumentException("Payment amount must be positive", nameof(amount));
            if (string.IsNullOrWhiteSpace(reference)) throw new ArgumentException("Payment reference is required", nameof(reference));

            var payment = Payment.CreatePayment(tenantId, Id, amount, paymentMode, reference);
            Payments.Add(payment);
            RecalculateTotals();

            AddDomainEvent(new PaymentReceivedEvent(
                tenantId,
                StudentAccountId,
                studentNumber,
                Money.Create(amount),
                reference,
                paymentMode,
                TermId));

            return payment;
        }

        /// <summary>
        /// Updates a payment's method. Raises no event — payment mode is not relevant to ledger entries.
        /// </summary>
        /// <param name="paymentId"></param>
        /// <param name="newPaymentMode"></param>
        public void UpdatePaymentMode(PaymentId paymentId, PaymentMode newPaymentMode)
        {
            var payment = Payments.FirstOrDefault(p => p.Id == paymentId)
                ?? throw new InvalidOperationException($"Payment with ID {paymentId} not found");
            payment.UpdatePaymentMode(newPaymentMode);
        }

        // --- Refund related methods ---

        /// <summary>
        /// Records a refund. Raises RefundProcessedEvent so the event handler can create the ledger entry.
        /// </summary>
        public Refund MakeRefund(int tenantId, string description, decimal amount, AcademicTermId academicTermId, StudentNumber studentNumber)
        {
            if (amount <= 0) throw new ArgumentException("Refund amount must be positive", nameof(amount));
            if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Refund description is required", nameof(description));

            if (Balance >= 0)
                throw new InvalidOperationException(
                    "Refund cannot be processed: the student has no credit balance (no overpayment on record).");

            var availableCredit = Math.Abs(Balance);
            if (amount > availableCredit)
                throw new InvalidOperationException(
                    $"Refund amount ({amount:C}) exceeds the available credit ({availableCredit:C}).");

            var refund = Refund.CreateRefund(tenantId, Id, description, amount, academicTermId);
            Refunds.Add(refund);
            RecalculateTotals();

            AddDomainEvent(new RefundProcessedEvent(
                tenantId,
                StudentAccountId,
                studentNumber,
                Money.Create(amount),
                description,
                academicTermId));

            return refund;
        }

        /// <summary>
        /// Updates a refund's description. Raises no event — refund description is not relevant to ledger entries.
        /// </summary>
        /// <param name="refundId"></param>
        /// <param name="newDescription"></param>
        public void UpdateRefundDescription(RefundId refundId, string newDescription)
        {
            var refund = Refunds.FirstOrDefault(r => r.Id == refundId)
                ?? throw new InvalidOperationException($"Refund with ID {refundId} not found");
            refund.UpdateDescription(newDescription);
        }


        /// <summary>
        /// Removes a refund. Raises no event — refund removal is not relevant to ledger entries.
        /// </summary>
        /// <param name="refundId"></param>
        public void RemoveRefund(RefundId refundId)
        {
            var refund = Refunds.FirstOrDefault(r => r.Id == refundId)
                ?? throw new InvalidOperationException($"Refund with ID {refundId} not found");
            Refunds.Remove(refund);
            RecalculateTotals();
        }

        /// <summary>
        /// Checks if a bill with the given description is already assigned for the specified term.
        /// </summary>
        /// <param name="description"></param>
        /// <param name="termId"></param>
        /// <returns></returns>
        public bool IsBillAlreadyAssigned(string description, AcademicTermId termId)
        {
            if (string.IsNullOrWhiteSpace(description)) return false;
            var desc = description.Trim();
            return Bills.Any(b => b.AcademicTermId == termId &&
                                  string.Equals(b.Description, desc, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Checks whether a bill from a specific schedule has already been assigned for the given term.</summary>
        public bool IsBillAlreadyAssigned(BillScheduleId scheduleId, AcademicTermId termId)
            => Bills.Any(b => b.BillScheduleId == scheduleId && b.AcademicTermId == termId);

        /// <summary>
        /// Adds CarryForward entry for this line. This is used when creating a new BillPaymentLine for a term, to carry forward any outstanding balance from the previous term's BillPaymentLine.
        /// </summary>
        /// <param name="amount"></param>
        /// <param name="description"></param>
        /// <param name="academicTermId"></param>
        public void AddCarryForward(Money amount, CarryForwardType type)
        {
            var carryForward = BalanceCarryForward.CreateCarryForward(TenantId, Id, amount, type);
            CarryForwards.Add(carryForward);
            RecalculateTotals();
        }

        /// <summary>
        /// Returns the outstanding balance data to carry forward to the next term's BillPaymentLine.
        /// Returns null if there is no outstanding balance.
        /// Amount is signed: positive = arrears (student owes), negative = overpayment (credit to next term).
        /// </summary>
        public (Money Amount, CarryForwardType Type)? GenerateBalanceCarryForward()
        {
            if (Balance == 0) return null;

            var type = Balance > 0 ? CarryForwardType.Arrears : CarryForwardType.Overpayment;
            // Balance is already signed correctly: positive for arrears, negative for overpayment
            return (Money.Create(Balance), type);
        }

        /// <summary>
        /// Marks this BillPaymentLine as not current. This is used when creating a new BillPaymentLine for a term, to mark the previous term's line as historical.
        /// </summary>
        public void NotCurrent() => IsCurrent = false;

        private void RecalculateTotals()
        {
            TotalBill = Bills.Sum(b => b.NetAmount);
            TotalPaid = Payments.Sum(p => p.Amount);
            TotalRefunds = Refunds.Sum(r => r.Amount);
            CarryForward = CarryForwards.Sum(c => c.Amount.Amount);
        }
    }
}

