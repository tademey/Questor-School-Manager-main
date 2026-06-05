namespace FeeManagerApplication.Students.DTOs
{
    public class StudentFilterDTO
    {
        public int? GradeID { get; set; }
        public int? LevelID { get; set; }
        public bool? IsActive { get; set; }
        public int? InactiveReason { get; set; } // Filter by inactive reason
        public string? SearchText { get; set; }
        public string SortBy { get; set; } = "LastName"; // Default sort by last name
        public bool SortDescending { get; set; } = false;
        
        // Pagination properties
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }
}
