using FeeManagerApplication.Grades.DTOs;
using FeeManagerApplication.Students.DTOs;

namespace FeeManagerWeb.Models
{
    public class GradeStudentsViewModel
    {
        public GradeDTO Grade { get; set; } = null!;
        public IEnumerable<StudentDTO> Students { get; set; } = new List<StudentDTO>();
        public int TotalStudents { get; set; }
        public int MaleStudents { get; set; }
        public int FemaleStudents { get; set; }
        public IEnumerable<GradeDTO> AllGrades { get; set; } = new List<GradeDTO>();
        
        // Statistics
        public string GradeName => Grade?.GradeName ?? "Unknown Grade";
        public string LevelName => Grade?.LevelName ?? "Unknown Level";
        public int LevelNumber => Grade?.LevelNumber ?? 0;
        public bool IsGradeActive => Grade?.IsActive ?? false;
    }
}
