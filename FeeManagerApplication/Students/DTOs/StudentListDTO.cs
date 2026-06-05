using System.Collections.Generic;

namespace FeeManagerApplication.Students.DTOs
{
    public class StudentListDTO
    {
        public IEnumerable<StudentDTO> Students { get; set; } = new List<StudentDTO>();
        public int TotalCount { get; set; }
        public int ActiveCount { get; set; }
        public int InactiveCount { get; set; }
        public string? FilterGradeName { get; set; }
        public string? FilterLevelName { get; set; }
        
        // Pagination properties
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 50;
        public int TotalPages { get; set; }
        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }
}
