using FeeManagerDomain.Students;
using FeeManagerWeb.Validators;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerWeb.Models
{
    public class DeactivateStudentViewModel
    {
        public Guid StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentNumber { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Please select a reason for deactivation")]
        public StudentInactiveReason Reason { get; set; }
        
        [RequiredNotesForReason]
        public string? Notes { get; set; }
        
        public SelectList? ReasonOptions => new SelectList(new[]
        {
            new { Value = StudentInactiveReason.Transferred, Text = "Transferred to another school" },
            new { Value = StudentInactiveReason.Suspended, Text = "Suspended (temporary)" },
            new { Value = StudentInactiveReason.Withdrawn, Text = "Withdrawn voluntarily" },
            new { Value = StudentInactiveReason.Graduated, Text = "Graduated" },
            new { Value = StudentInactiveReason.Expelled, Text = "Expelled (disciplinary)" },
            new { Value = StudentInactiveReason.Deceased, Text = "Deceased" },
            new { Value = StudentInactiveReason.Other, Text = "Other" }
        }, "Value", "Text");
    }
}
