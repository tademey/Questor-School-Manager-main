using System;
using System.ComponentModel.DataAnnotations;
using FeeManagerDomain.AcademicPeriod;

namespace FeeManagerDomain.Finance
{
    public class Refund
    {
        public RefundId Id { get; private set; }
        public int TenantId {get; private set;}
        [Required]
        public BillPaymentLineId BillPaymentLineId { get; private set; }
        
        [Required]
        [MaxLength(500)]
        public string Description { get; private set; } = string.Empty;
        
        [Required]
        public decimal Amount { get; private set; }
        
        [Required]
        public AcademicTermId AcademicTermId { get; private set; }
        
        public DateTime CreatedDate { get; private set; }

        // Private constructor for EF Core
        private Refund() { }

        // Private constructor for factory method
        private Refund(int tenantId, BillPaymentLineId billPaymentLineId, string description, decimal amount, AcademicTermId academicTermId)
        {
            Id = RefundId.New();
            TenantId = tenantId;
            BillPaymentLineId = billPaymentLineId;
            Description = description?.Trim() ?? throw new ArgumentNullException(nameof(description));
            Amount = amount;
            AcademicTermId = academicTermId;
            CreatedDate = DateTime.UtcNow;
        }

        // Factory method for creating new Refund
        public static Refund CreateRefund(int tenantId, BillPaymentLineId billPaymentLineId, string description, decimal amount, AcademicTermId academicTermId)
        {
            if (tenantId <= 0)
                throw new ArgumentException("Tenant ID must be greater than zero", nameof(tenantId));

            if (billPaymentLineId == default)
                throw new ArgumentException("Bill payment line ID must be valid", nameof(billPaymentLineId));
                
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description cannot be null or empty", nameof(description));
                
            if (amount <= 0)
                throw new ArgumentException("Refund amount must be greater than zero", nameof(amount));
                
            if (academicTermId == default)
                throw new ArgumentException("Academic term ID must be valid", nameof(academicTermId));

            return new Refund(tenantId, billPaymentLineId, description, amount, academicTermId);
        }

       
        // Business method to update refund description
        public void UpdateDescription(string newDescription)
        {
            if (string.IsNullOrWhiteSpace(newDescription))
                throw new ArgumentException("Description cannot be null or empty", nameof(newDescription));
                
            Description = newDescription.Trim();
        }
        
       
    }
}
