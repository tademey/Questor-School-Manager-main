using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.AcademicPeriod.DTOs
{
    public class EditTermDatesDTO
    {
        public int ID { get; set; }
        
        [Required(ErrorMessage = "Start date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }
        
        [Required(ErrorMessage = "End date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }
    }
}
