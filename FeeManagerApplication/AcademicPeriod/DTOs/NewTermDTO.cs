using System;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.AcademicPeriod.DTOs
{
    public class NewTermDTO
    {
        public NewTermDTO()
        {
            // Initialize dates to current date in UTC
            var today = DateTime.UtcNow.Date;
            StartDate = today;
            EndDate = today;
        }
        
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
    }
}