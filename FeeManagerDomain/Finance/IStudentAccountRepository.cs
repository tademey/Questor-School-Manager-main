using FeeManagerDomain.Grades;
using FeeManagerDomain.Students;

namespace FeeManagerDomain.Finance
{
    public interface IStudentAccountRepository
    {
        Task<StudentAccount?> GetByIdAsync(StudentAccountId id);
        Task<StudentAccount?> GetByStudentIdAsync(StudentId studentId);
        Task<StudentAccount?> GetByStudentNumberAsync(string studentNumber);
        Task<IEnumerable<StudentAccount>> GetAllActiveAccountsAsync();
        Task<IEnumerable<StudentAccount>> GetActiveAccountsByGradeAsync(GradeId gradeId);
        Task<StudentAccount> AddAsync(StudentAccount studentAccount);
        Task<StudentAccount> UpdateAsync(StudentAccount studentAccount);
        Task<bool> DeleteAsync(StudentAccountId id);
        Task<bool> AccountExistsAsync(string studentNumber);
    }
}
