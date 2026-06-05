using System;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.AcademicPeriod.DTOs
{
    public class EditTermDTO
    {
        public int ID { get; set; }
        public int AcademicYearID { get; set; }
        
        [Required(ErrorMessage = "Term name is required")]
        [Display(Name = "Term Name")]
        public string TermName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Term number is required")]
        [Range(1, 3, ErrorMessage = "Term number must be between 1 and 3")]
        [Display(Name = "Term Number")]
        public int TermNumber { get; set; }
        
        [Required(ErrorMessage = "Start date is required")]
        [Display(Name = "Term Start Date")]
        public DateTime StartDate { get; set; }
        
        [Required(ErrorMessage = "End date is required")]
        [Display(Name = "Term End Date")]
        public DateTime EndDate { get; set; }
        
        // Read-only properties for display
        public string YearName { get; set; } = string.Empty;
        public DateTime YearStartDate { get; set; }
        public DateTime YearEndDate { get; set; }
    }
}
