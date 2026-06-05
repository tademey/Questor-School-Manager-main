using System;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.Finance.DTOs
{
    public class CreateStudentAccountDTO
    {
        [Required]
        public int StudentID { get; set; }
        
        [Required]
        [StringLength(20)]
        public string StudentNumber { get; set; } = string.Empty;
    }
}
