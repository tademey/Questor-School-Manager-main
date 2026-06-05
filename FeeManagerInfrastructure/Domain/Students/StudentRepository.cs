using FeeManagerDomain.Grades;
using FeeManagerDomain.Students;
using FeeManagerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerInfrastructure.Domain.Students
{
    public class StudentRepository : IStudentRepository
    {
        private readonly FeeManagerDbContext _context;

        public StudentRepository(FeeManagerDbContext context)
        {
            _context = context;
        }

        public async Task<Student?> GetByIdAsync(StudentId id)
        {
            return await _context.Students
                .Include(s => s.Grade)
                    .ThenInclude(g => g!.Level)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Student?> GetByStudentNumberAsync(string studentNumber)
        {
            return await _context.Students
                .Include(s => s.Grade)
                    .ThenInclude(g => g!.Level)
                .FirstOrDefaultAsync(s => s.StudentNumber.Value == studentNumber);
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _context.Students
                .Include(s => s.Grade)
                    .ThenInclude(g => g!.Level)
                .ToListAsync();
        }

        public async Task<IEnumerable<Student>> GetActiveStudentsAsync()
        {
            return await _context.Students
                .Where(s => s.IsActive)
                .Include(s => s.Grade)
                    .ThenInclude(g => g!.Level)
                .ToListAsync();
        }

        public async Task<IEnumerable<Student>> GetInactiveStudentsAsync()
        {
            return await _context.Students
                .Where(s => !s.IsActive)
                .Include(s => s.Grade)
                    .ThenInclude(g => g!.Level)
                .ToListAsync();
        }

        public async Task<Student> AddAsync(Student student)
        {
            _context.Students.Add(student);
            return student;
        }

        public async Task<Student> UpdateAsync(Student student)
        {
            _context.Students.Update(student);
            return student;
        }

        public async Task<bool> DeleteAsync(StudentId id)
        {
            var student = await _context.Students.FindAsync(id.Value);
            if (student != null)
            {
                _context.Students.Remove(student);
                return true;
            }
            return false;
        }

        public async Task<IEnumerable<Student>> FindByGradeIdAsync(GradeId? gradeId)
        {
            return await _context.Students
                .Include(s => s.Grade)
                    .ThenInclude(g => g!.Level)
                .Where(s => s.GradeId == gradeId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Student>> FindByActiveStatusAsync(bool isActive)
        {
            return await _context.Students
                .Include(s => s.Grade)
                    .ThenInclude(g => g!.Level)
                .Where(s => s.IsActive == isActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<Student>> FindByGradeIdAndActiveStatusAsync(GradeId gradeId, bool isActive)
        {
            return await _context.Students
                .Include(s => s.Grade)
                    .ThenInclude(g => g!.Level)
                .Where(s => s.GradeId == gradeId && s.IsActive == isActive)
                .OrderBy(s => s.StudentNumber.Value)
                .ToListAsync();
        }

        public async Task<int> GetHighestAdmissionNumberForYearAsync(int year)
        {
            // Get the year prefix (e.g., 25 for 2025)
            var yearPrefix = year % 100;
            var startRange = yearPrefix * 1000;
            var endRange = startRange + 999;

            // Query is already tenant-filtered by global query filter.
            var maxValue = await _context.Students
                .Where(s => s.AdmissionNumber.Value >= startRange && s.AdmissionNumber.Value <= endRange)
                .Select(s => (int?)s.AdmissionNumber.Value)
                .MaxAsync();

            return maxValue ?? 0;
        }

        public async Task<int> GetHighestStudentNumberSequenceForYearAsync(int year)
        {
            // Extract last 2 digits of the year for YxxxxY format
            var lastTwoDigits = year % 100;
            var tensDigit = lastTwoDigits / 10;      // For 2025: 25/10 = 2
            var onesDigit = lastTwoDigits % 10;      // For 2025: 25%10 = 5
            var yearPrefix = tensDigit.ToString();
            var yearSuffix = onesDigit.ToString();

            // Query only required strings (already tenant filtered)
            var sequences = await _context.Students
                .Where(s => s.StudentNumber.Value.Length == 6 &&
                            s.StudentNumber.Value.StartsWith(yearPrefix) &&
                            s.StudentNumber.Value.EndsWith(yearSuffix))
                .Select(s => s.StudentNumber.Value.Substring(1, 4))
                .ToListAsync();

            if (sequences.Count == 0)
                return 1000; // Will become 1001

            int maxSeq = 1000;
            foreach (var seqStr in sequences)
            {
                if (int.TryParse(seqStr, out var seq) && seq >= 1001 && seq > maxSeq)
                    maxSeq = seq;
            }
            return maxSeq;
        }

        public async Task<bool> StudentNumberExistsAsync(string studentNumber)
        {
            if (string.IsNullOrWhiteSpace(studentNumber))
                return false;

            // Tenant scope ensured by global filter
            return await _context.Students.AnyAsync(s => s.StudentNumber.Value == studentNumber);
        }

        public async Task<bool> AdmissionNumberExistsAsync(int admissionNumber)
        {
            // Tenant scope ensured by global filter
            return await _context.Students.AnyAsync(s => s.AdmissionNumber.Value == admissionNumber);
        }

        /// <summary>
        /// Gets the underlying database context for transaction management.
        /// Use with caution - intended for wrapping multiple operations in a single transaction.
        /// </summary>
        public DbContext GetDbContext()
        {
            return _context;
        }
    }
}
