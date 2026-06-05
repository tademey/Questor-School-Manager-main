using System.Collections.Generic;
using System.Threading.Tasks;
using FeeManagerDomain.Grades;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerDomain.Students
{
    public interface IStudentRepository
    {
       // Async methods
        Task<Student?> GetByIdAsync(StudentId id);
        Task<Student?> GetByStudentNumberAsync(string studentNumber);
        Task<IEnumerable<Student>> GetAllAsync();
        Task<IEnumerable<Student>> GetActiveStudentsAsync();
        Task<IEnumerable<Student>> GetInactiveStudentsAsync();
        Task<Student> AddAsync(Student student);
        Task<Student> UpdateAsync(Student student);
        Task<bool> DeleteAsync(StudentId id);
        Task<IEnumerable<Student>> FindByGradeIdAsync(GradeId? gradeId);
        Task<IEnumerable<Student>> FindByActiveStatusAsync(bool isActive);
        Task<IEnumerable<Student>> FindByGradeIdAndActiveStatusAsync(GradeId gradeId, bool isActive);
        Task<int> GetHighestAdmissionNumberForYearAsync(int year);
        Task<int> GetHighestStudentNumberSequenceForYearAsync(int year);
        Task<bool> StudentNumberExistsAsync(string studentNumber);
        Task<bool> AdmissionNumberExistsAsync(int admissionNumber);

        /// <summary>
        /// Gets the underlying database context for transaction management.
        /// Use with caution - intended for wrapping multiple operations in a single transaction.
        /// </summary>
        DbContext GetDbContext();
    }
}
