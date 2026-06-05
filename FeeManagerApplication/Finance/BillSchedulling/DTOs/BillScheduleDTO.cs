using System;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.Finance.BillSchedulling.DTOs
{
    public class BillScheduleDTO
    {
        public Guid Id { get; set; }
        
        public Guid BillItemId { get; set; }
        
        public Guid GradeId { get; set; }
        
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero")]
        public decimal Amount { get; set; }
        
        public Guid AcademicTermId { get; set; }
        
        public string? Description { get; set; }
        
        public DateTime CreatedDate { get; set; }
        
        // Navigation properties for display
        public string? BillCode { get; set; }
        public string? BillName { get; set; }
        public string? GradeName { get; set; }
        public string? AcademicTermName { get; set; }
    }
}
