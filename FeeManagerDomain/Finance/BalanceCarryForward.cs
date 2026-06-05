using System;
using FeeManagerDomain.Common.ValueObjects;

namespace FeeManagerDomain.Finance
{
    /// <summary>
    /// Indicates the type of balance carry forward between billing periods
    /// </summary>
    public enum CarryForwardType
    {
       
        Arrears = 0,

        Overpayment = 1
    }

    public class BalanceCarryForward
    {
        public BalanceCarryForwardId Id { get; private set; }
        public int TenantId { get; private set; }
        public BillPaymentLineId BillPaymentLineId { get; private set; }
        public Money Amount { get; private set; }
        public CarryForwardType Type { get; private set; }
        public DateTime CreatedDate { get; private set; }

        // Private constructor for EF Core
        private BalanceCarryForward() { }

        // Private constructor for factory method
        private BalanceCarryForward(int tenantId, BillPaymentLineId billPaymentLineId, Money amount, CarryForwardType type)
        {
            Id = BalanceCarryForwardId.New();
            TenantId = tenantId;
            BillPaymentLineId = billPaymentLineId;
            Amount = amount;
            Type = type;
            CreatedDate = DateTime.UtcNow;
        }

        // Factory method for creating new Carry Forward
        public static BalanceCarryForward CreateCarryForward(int tenantId, BillPaymentLineId billPaymentLineId, Money amount, CarryForwardType type)
        {
            if (tenantId <= 0)
                throw new ArgumentException("Tenant ID must be greater than zero", nameof(tenantId));

            if (billPaymentLineId == default)
                throw new ArgumentException("Bill payment line ID must be valid", nameof(billPaymentLineId));
                
            if (amount == null)
                throw new ArgumentNullException(nameof(amount), "Amount must be provided");

            return new BalanceCarryForward(tenantId, billPaymentLineId, amount, type);
        }

    }
}