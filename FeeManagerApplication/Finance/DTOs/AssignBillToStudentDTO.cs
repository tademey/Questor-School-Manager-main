using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.Finance.DTOs
{
    public class AssignBillToStudentDTO
    {
        [Required]
        [StringLength(20)]
        [Display(Name = "Student Number")]
        public string StudentNumber { get; set; } = string.Empty;
        
        [Display(Name = "Student Name")]
        public string StudentName { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Display(Name = "Bill Description")]
        public string BillDescription { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 999999.99, ErrorMessage = "Amount must be greater than 0")]
        [Display(Name = "Amount")]
        public decimal Amount { get; set; }
    }
}
