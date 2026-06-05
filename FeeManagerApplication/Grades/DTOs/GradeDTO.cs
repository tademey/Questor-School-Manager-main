namespace FeeManagerApplication.Grades.DTOs
{
    public class GradeDTO
    {
        public Guid Id { get; set; }
        public int GradeNumber { get; set; }
        public string GradeName { get; set; } = string.Empty;
        public Guid LevelId { get; set; }
        public string LevelName { get; set; } = string.Empty;
        public int LevelNumber { get; set; }
        public bool IsActive { get; set; }
        public int MaxCapacity { get; set; }
        public int CurrentEnrollment { get; set; }
        public int TenantId { get; set; }
        public DateTime CreatedDate { get; set; }
        public string FullDisplayName => $"{LevelName} - {GradeName}";
    }
}
