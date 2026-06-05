using FeeManagerDomain.Grades;
using FeeManagerDomain.Staff;
using FeeManagerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerInfrastructure.Domain.Staff
{
    public class StaffRepository : IStaffRepository
    {
        private readonly FeeManagerDbContext _context;

        public StaffRepository(FeeManagerDbContext context)
        {
            _context = context;
        }

        public async Task<FeeManagerDomain.Staff.Staff?> GetByIdAsync(StaffId id)
        {
            return await _context.Staff
                .Include(s => s.GradeAssignments)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task AddAsync(FeeManagerDomain.Staff.Staff staff)
        {
            _context.Staff.Add(staff);
        }

        public async Task UpdateAsync(FeeManagerDomain.Staff.Staff staff)
        {
            _context.Staff.Update(staff);
        }

        public async Task DeleteAsync(StaffId id)
        {
            var staff = await _context.Staff.FindAsync(id.Value);
            if (staff != null)
                _context.Staff.Remove(staff);
        }

        public async Task<FeeManagerDomain.Staff.Staff?> GetByStaffNumberAsync(string staffNumber)
        {
            return await _context.Staff
                .Include(s => s.GradeAssignments)
                .FirstOrDefaultAsync(s => s.StaffNumber.Value == staffNumber);
        }

        public async Task<IReadOnlyList<FeeManagerDomain.Staff.Staff>> GetByTypeAsync(StaffType staffType, bool activeOnly = true)
        {
            var query = _context.Staff
                .Include(s => s.GradeAssignments)
                .Where(s => s.StaffType == staffType);

            if (activeOnly)
                query = query.Where(s => s.IsActive);

            return await query.OrderBy(s => s.Name.LastName).ThenBy(s => s.Name.FirstName).ToListAsync();
        }

        public async Task<IReadOnlyList<FeeManagerDomain.Staff.Staff>> FindByGradeIdAsync(GradeId gradeId)
        {
            return await _context.Staff
                .Include(s => s.GradeAssignments)
                .Where(s => s.GradeAssignments.Any(a => a.GradeId == gradeId.Value))
                .OrderBy(s => s.Name.LastName)
                .ThenBy(s => s.Name.FirstName)
                .ToListAsync();
        }

        public async Task<FeeManagerDomain.Staff.Staff?> GetClassTeacherForGradeAsync(GradeId gradeId)
        {
            return await _context.Staff
                .Include(s => s.GradeAssignments)
                .FirstOrDefaultAsync(s => s.GradeAssignments.Any(a => a.GradeId == gradeId.Value && a.IsClassTeacher));
        }

        public async Task<int> GetHighestStaffNumberSequenceAsync()
        {
            var highestNumber = await _context.Staff
                .Where(s => s.StaffNumber.Value.StartsWith("ST"))
                .Select(s => s.StaffNumber.Value)
                .ToListAsync();

            if (!highestNumber.Any())
                return 0;

            return highestNumber
                .Select(n => int.TryParse(n.Substring(2), out var seq) ? seq : 0)
                .DefaultIfEmpty(0)
                .Max();
        }
    }
}
