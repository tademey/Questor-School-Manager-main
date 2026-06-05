using System;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.AcademicPeriod.DTOs
{
    public class EditYearDTO
    {
        public int ID { get; set; }
        
        [Required(ErrorMessage = "Year name is required")]
        [Display(Name = "Academic Year Name")]
        public string YearName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Start date is required")]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }
        
        [Required(ErrorMessage = "End date is required")]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }
    }
}
