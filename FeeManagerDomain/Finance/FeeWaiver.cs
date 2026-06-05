using System;

namespace FeeManagerDomain.Finance
{
    public enum WaiverType
    {
        // Ghana-specific
        GovernmentScholarship = 1,      // SSNIT, GETFUND, Students Loan Trust
        CapitationGrant = 2,            // GES capitation applied as credit
        StaffChildDiscount = 3,
        AcademicExcellence = 4,         // Top performers
        SportsExcellence = 5,
        HardshipBursary = 6,            // School-funded hardship relief
        PTAApprovedWaiver = 7,          // PTA-voted concessions
        OrphanOrVulnerable = 8,         // OVC support
        ManagementDiscretion = 9,       // Headmaster/Board discretion
        CorrectionAdjustment = 10       // Billing error correction
    }

    public enum WaiverBasis
    {
        FullBill = 1,
        FixedAmount = 2,
        Percentage = 3
    }

    public class FeeWaiver
    {
        public FeeWaiverId Id { get; private set; }
        public int TenantId { get; private set; }

        public BillId BillId { get; private set; }
        public WaiverType Type { get; private set; }
        public WaiverBasis Basis { get; private set; }

        // One of these will have a value based on Basis
        public decimal? FixedAmount { get; private set; }
        public decimal? Percentage { get; private set; }

        // Computed effective waiver amount (set when applied)
        public decimal EffectiveWaiverAmount { get; private set; }
        public string Reason { get; private set; } = string.Empty;
        public DateTime CreatedDate { get; private set; }

        
        private FeeWaiver() { }

        public static FeeWaiver ApplyWaiver(
            int tenantId,
            BillId billId,
            WaiverType type,
            WaiverBasis basis,
            string reason,
            decimal? fixedAmount = null,
            decimal? percentage = null)
        {
            if (tenantId <= 0) throw new ArgumentException("Tenant ID required", nameof(tenantId));
            if (billId == default) throw new ArgumentException("Bill ID required", nameof(billId));
            if (string.IsNullOrWhiteSpace(reason)) throw new ArgumentException("Waiver reason required", nameof(reason));

            if (basis == WaiverBasis.FixedAmount && (fixedAmount == null || fixedAmount <= 0))
                throw new ArgumentException("Fixed amount required for FixedAmount basis", nameof(fixedAmount));

            if (basis == WaiverBasis.Percentage && (percentage == null || percentage <= 0 || percentage > 100))
                throw new ArgumentException("Percentage between 1 and 100 required for Percentage basis", nameof(percentage));

            return new FeeWaiver
            {
                Id = FeeWaiverId.New(),
                TenantId = tenantId,
                BillId = billId,
                Type = type,
                Basis = basis,
                FixedAmount = fixedAmount,
                Percentage = percentage,
                Reason = reason.Trim(),
                CreatedDate = DateTime.UtcNow,
            };
        }

        

        /// <summary>
        /// Marks waiver as applied after ledger entry has been created.
        /// </summary>
        public void MarkApplied(decimal effectiveAmount)
        {
            EffectiveWaiverAmount = effectiveAmount;
        }

        /// <summary>
        /// Updates this waiver in-place. Recalculates EffectiveWaiverAmount using
        /// the net bill amount available as if this waiver were not yet applied.
        /// </summary>
        internal void Update(WaiverType type, WaiverBasis basis, string reason,
            decimal? fixedAmount, decimal? percentage, decimal availableNetAmount)
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Waiver reason is required", nameof(reason));
            if (basis == WaiverBasis.FixedAmount && (fixedAmount == null || fixedAmount <= 0))
                throw new ArgumentException("Fixed amount required for FixedAmount basis", nameof(fixedAmount));
            if (basis == WaiverBasis.Percentage && (percentage == null || percentage <= 0 || percentage > 100))
                throw new ArgumentException("Percentage between 1 and 100 required", nameof(percentage));

            Type = type;
            Basis = basis;
            Reason = reason.Trim();
            FixedAmount = fixedAmount;
            Percentage = percentage;
            EffectiveWaiverAmount = CalculateEffectiveAmount(availableNetAmount);
        }



        /// <summary>
        /// Computes the effective waiver amount given the bill's total amount.
        /// </summary>
        public decimal CalculateEffectiveAmount(decimal billAmount)
        {
            return Basis switch
            {
                WaiverBasis.FullBill => billAmount,
                WaiverBasis.FixedAmount => Math.Min(FixedAmount!.Value, billAmount),
                WaiverBasis.Percentage => Math.Round(billAmount * (Percentage!.Value / 100), 2),
                _ => throw new InvalidOperationException("Unknown waiver basis")
            };
        }
    }
}