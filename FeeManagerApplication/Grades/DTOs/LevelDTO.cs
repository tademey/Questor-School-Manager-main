namespace FeeManagerApplication.Grades.DTOs
{
    public class LevelDTO
    {
        public Guid Id { get; set; }
        public int LevelNumber { get; set; }
        public string LevelName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int TenantId { get; set; }
    }
}
