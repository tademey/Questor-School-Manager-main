using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Finance.BillSchedulling
{
    public class BillItem
    {
        public BillItemId Id { get; private set; }
    public int TenantId { get; private set; }
        
        [Required]
        [MaxLength(20)]
        public string BillCode { get; private set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string BillName { get; private set; } = string.Empty;
        
        [MaxLength(500)]
        public string? BillDescription { get; private set; }
        
        public int AllocationPriority { get; private set; } = 0;
        
        public DateTime CreatedDate { get; private set; }

        // Private constructor for EF Core
        private BillItem() { }

        // Factory method for creating new BillItem
        public static BillItem CreateBillItem(int tenantId, string billCode, string billName, string? billDescription = null, int allocationPriority = 0)
        {
            if (tenantId <= 0)
                throw new ArgumentException("Invalid tenant id", nameof(tenantId));
            if (string.IsNullOrWhiteSpace(billCode))
                throw new ArgumentException("Bill code cannot be null or empty", nameof(billCode));
            
            if (string.IsNullOrWhiteSpace(billName))
                throw new ArgumentException("Bill name cannot be null or empty", nameof(billName));

            return new BillItem
            {
                Id = BillItemId.New(),
                TenantId = tenantId,
                BillCode = billCode.Trim(),
                BillName = billName.Trim(),
                BillDescription = billDescription?.Trim(),
                AllocationPriority = allocationPriority,
                CreatedDate = DateTime.UtcNow
            };
        }

        // Business method to update bill details
        public void UpdateBillDetails(string billCode, string billName, string? billDescription = null, int allocationPriority = 0)
        {
            if (string.IsNullOrWhiteSpace(billCode))
                throw new ArgumentException("Bill code cannot be null or empty", nameof(billCode));
            if (string.IsNullOrWhiteSpace(billName))
                throw new ArgumentException("Bill name cannot be null or empty", nameof(billName));

            BillCode = billCode.Trim();
            BillName = billName.Trim();
            BillDescription = billDescription?.Trim();
            AllocationPriority = allocationPriority;
        }
    }
}