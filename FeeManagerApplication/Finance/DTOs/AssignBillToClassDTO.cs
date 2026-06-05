using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.Finance.DTOs
{
    public class AssignBillsToClassesDTO
    {
        [Required]
        [Display(Name = "Grades")]
        public List<Guid> GradeIds { get; set; } = new List<Guid>();
        
        [Display(Name = "Selected Grades")]
        public string GradeNames { get; set; } = string.Empty;
        
        [Display(Name = "Total Students")]
        public int StudentCount { get; set; }
        
        [Display(Name = "Update Existing Bills")]
        public bool UpdateExistingBills { get; set; } = false;
        
        [Display(Name = "Force Update All")]
        public bool ForceUpdateAll { get; set; } = false;
    }
}
