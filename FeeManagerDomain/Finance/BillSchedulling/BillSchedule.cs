using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Grades;

namespace FeeManagerDomain.Finance.BillSchedulling
{
    public class BillSchedule
    {
        public BillScheduleId Id { get; private set; }
        public int TenantId { get; private set; }
        
        public BillItemId BillItemId { get; protected set; }
        
        [MaxLength(500)]
        public string? Description { get; protected set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; protected set; }
        
        public int AllocationPriority { get; private set; } = 0;
        
        public AcademicTermId AcademicTermId { get; protected set; }
        
        public GradeId GradeId { get; protected set; }
        
        public DateTime CreatedDate { get; private set; }
        
        // Navigation properties
        public virtual BillItem BillItem { get; private set; } = null!;

        // Private constructor for EF Core
        private BillSchedule() { }

        // Factory method for creating new BillSchedule
        public static BillSchedule CreateBillSchedule(
            int tenantId,
            BillItemId billItemId, 
            decimal amount, 
            AcademicTermId academicTermId, 
            GradeId gradeId, 
            string? description = null,
            int allocationPriority = 0)
        {
            if (tenantId <= 0)
                throw new ArgumentException("Tenant ID must be greater than zero", nameof(tenantId));
            if (billItemId == default)
                throw new ArgumentException("Bill item ID must be valid", nameof(billItemId));
            
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero", nameof(amount));
            
            if (academicTermId == default)
                throw new ArgumentException("Academic term ID must be valid", nameof(academicTermId));
            
            if (gradeId == default)
                throw new ArgumentException("Grade ID must be valid", nameof(gradeId));

            return new BillSchedule
            {
                Id = BillScheduleId.New(),
                TenantId = tenantId,
                BillItemId = billItemId,
                Amount = amount,
                AcademicTermId = academicTermId,
                GradeId = gradeId,
                Description = description?.Trim(),
                AllocationPriority = allocationPriority,
                CreatedDate = DateTime.UtcNow
            };
        }

        // Business method to update amount
        public void UpdateAmount(decimal newAmount)
        {
            if (newAmount <= 0)
                throw new ArgumentException("Amount must be greater than zero", nameof(newAmount));

            Amount = newAmount;
        }

        // Business method to update description
        public void UpdateDescription(string? description)
        {
            Description = description?.Trim();
        }

        // Business method to update bill schedule details
        public void UpdateScheduleDetails(
            BillItemId billItemId,
            decimal amount,
            AcademicTermId academicTermId,
            GradeId gradeId,
            string? description = null)
        {
            if (billItemId == default)
                throw new ArgumentException("Bill item ID must be valid", nameof(billItemId));
            
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero", nameof(amount));
            
            if (academicTermId == default)
                throw new ArgumentException("Academic term ID must be valid", nameof(academicTermId));
            
            if (gradeId == default)
                throw new ArgumentException("Grade ID must be valid", nameof(gradeId));

            BillItemId = billItemId;
            Amount = amount;
            AcademicTermId = academicTermId;
            GradeId = gradeId;
            Description = description?.Trim();
        }

        // Business method to check if schedule matches criteria
        public bool MatchesScheduleCriteria(GradeId gradeId, AcademicTermId academicTermId, BillItemId billItemId)
        {
            return GradeId == gradeId && 
                   AcademicTermId == academicTermId && 
                   BillItemId == billItemId;
        }
    }
}