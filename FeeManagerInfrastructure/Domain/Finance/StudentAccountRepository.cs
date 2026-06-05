using FeeManagerDomain.Finance;
using FeeManagerDomain.Grades;
using FeeManagerDomain.Students;
using FeeManagerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerInfrastructure.Domain.Finance
{
    public class StudentAccountRepository : IStudentAccountRepository
    {
        private readonly FeeManagerDbContext _context;

        public StudentAccountRepository(FeeManagerDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<StudentAccount?> GetByIdAsync(StudentAccountId id)
        {
            return await _context.StudentAccounts
                .Include(sa => sa.Student)
                    .ThenInclude(s => s!.Grade)
                .FirstOrDefaultAsync(sa => sa.Id == id);
        }

        public async Task<StudentAccount?> GetByStudentIdAsync(StudentId studentId)
        {
            return await _context.StudentAccounts
                .Include(sa => sa.Student)
                    .ThenInclude(s => s!.Grade)
                .FirstOrDefaultAsync(sa => sa.StudentId == studentId);
        }

        public async Task<StudentAccount?> GetByStudentNumberAsync(string studentNumber)
        {
            return await _context.StudentAccounts
                .Include(sa => sa.Student)
                    .ThenInclude(s => s!.Grade)
                .FirstOrDefaultAsync(sa => sa.StudentNumber.Value == studentNumber);
        }

        public async Task<IEnumerable<StudentAccount>> GetAllActiveAccountsAsync()
        {
            return await _context.StudentAccounts
                .Include(sa => sa.Student)
                    .ThenInclude(s => s!.Grade)
                .Where(sa => sa.Student != null && sa.Student.IsActive && sa.IsActive)
                .OrderBy(sa => sa.StudentNumber.Value)
                .ToListAsync();
        }

        public async Task<IEnumerable<StudentAccount>> GetActiveAccountsByGradeAsync(GradeId gradeId)
        {
            return await _context.StudentAccounts
                .Include(sa => sa.Student)
                .Where(sa => sa.Student != null &&
                             sa.Student.IsActive &&
                             sa.IsActive &&
                             sa.Student.GradeId == gradeId)
                .OrderBy(sa => sa.StudentNumber.Value)
                .ToListAsync();
        }

        public async Task<StudentAccount> AddAsync(StudentAccount studentAccount)
        {
            _context.StudentAccounts.Add(studentAccount);
            return studentAccount;
        }

        public async Task<StudentAccount> UpdateAsync(StudentAccount studentAccount)
        {
            _context.StudentAccounts.Update(studentAccount);
            return studentAccount;
        }

        public async Task<bool> DeleteAsync(StudentAccountId id)
        {
            var studentAccount = await _context.StudentAccounts.FindAsync(id.Value);
            if (studentAccount == null)
                return false;

            _context.StudentAccounts.Remove(studentAccount);
            return true;
        }

        public async Task<bool> AccountExistsAsync(string studentNumber)
        {
            return await _context.StudentAccounts
                .AnyAsync(sa => sa.StudentNumber.Value == studentNumber);
        }
    }
}

