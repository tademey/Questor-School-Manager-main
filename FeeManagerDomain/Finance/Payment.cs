using System;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Finance
{
    public class Payment
    {
        public PaymentId Id { get; private set; }
        public int TenantId {get; private set;}
         
        [Required]
        public BillPaymentLineId BillPaymentLineId { get; private set; }
        public virtual BillPaymentLine? BillPaymentLine { get; private set; }
        
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero")]
        public decimal Amount { get; private set; }
        
        [Required]
        public DateTime PaymentDate { get; private set; }
        
        [Required]
        public PaymentMode PaymentMode { get; private set; }
        
        [Required]
        [StringLength(100)]
        public string Reference { get; private set; } = string.Empty;
        
       
        
        // Private constructor for EF Core
        private Payment() { }
        
        // Private constructor for factory method
        private Payment(int tenantId, BillPaymentLineId billPaymentLineId, decimal amount, PaymentMode paymentMode, string reference)
        {
            Id = PaymentId.New();
            TenantId = tenantId;
            BillPaymentLineId = billPaymentLineId;
            Amount = amount;
            PaymentMode = paymentMode;
            Reference = reference?.Trim() ?? throw new ArgumentNullException(nameof(reference));
            PaymentDate = DateTime.UtcNow;
        }

        // Factory method for creating new Payment
        public static Payment CreatePayment(int tenantId, BillPaymentLineId billPaymentLineId, decimal amount, PaymentMode paymentMode, string reference)
        {
            if (tenantId <= 0)
                throw new ArgumentException("Tenant ID must be greater than zero", nameof(tenantId));
            if (billPaymentLineId == default)
                throw new ArgumentException("Bill payment line ID must be valid", nameof(billPaymentLineId));
                
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero", nameof(amount));
                
            if (!Enum.IsDefined(typeof(PaymentMode), paymentMode))
                throw new ArgumentException("Invalid payment mode", nameof(paymentMode));
                
            if (string.IsNullOrWhiteSpace(reference))
                throw new ArgumentException("Reference cannot be null or empty", nameof(reference));

            return new Payment(tenantId, billPaymentLineId, amount, paymentMode, reference);
        }

        // Business method to update payment mode
        public void UpdatePaymentMode(PaymentMode newPaymentMode)
        {
            PaymentMode = newPaymentMode;
        }

       
    }
}
