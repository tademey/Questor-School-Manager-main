using FeeManagerDomain.Students;

namespace FeeManagerApplication.Students.DTOs
{
    /// <summary>
    /// DTO for student deactivation request with reason and notes
    /// </summary>
    public class DeactivateStudentDTO
    {
        public Guid StudentId { get; set; }
        public StudentInactiveReason Reason { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
