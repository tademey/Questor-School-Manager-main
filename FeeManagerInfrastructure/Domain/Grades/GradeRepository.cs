using Microsoft.EntityFrameworkCore;
using FeeManagerDomain.Grades;
using FeeManagerInfrastructure.Data;

namespace FeeManagerInfrastructure.Domain.Grades
{
    public class GradeRepository : IGradeRepository
    {
        private readonly FeeManagerDbContext _context;

        public GradeRepository(FeeManagerDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public Task AddAsync(Grade grade)
        {
            if (grade == null) throw new ArgumentNullException(nameof(grade));
            _context.Grades.Add(grade);
            return Task.CompletedTask;
        }

        public async Task<bool> GradeExistsAsync(LevelId levelId, int gradeNumber)
        {
            return await _context.Grades.AnyAsync(g => g.LevelId == levelId && g.GradeNumber == gradeNumber);
        }

        public async Task<bool> GradeNameExistsAsync(string gradeName)
        {
            if (string.IsNullOrWhiteSpace(gradeName)) return false;
            return await _context.Grades.AnyAsync(g => g.GradeName.ToLower() == gradeName.ToLower());
        }

        public async Task<bool> GradeNameExistsExcludingCurrentAsync(string gradeName, GradeId excludeGradeId)
        {
            if (string.IsNullOrWhiteSpace(gradeName)) return false;
            return await _context.Grades.AnyAsync(g => g.GradeName.ToLower() == gradeName.ToLower() && g.Id != excludeGradeId);
        }

        public async Task<bool> HasStudentsEnrolledAsync(GradeId gradeId)
        {
            return await _context.Students.AnyAsync(s => s.GradeId == gradeId);
        }

        public Task AddLevelAsync(Level level)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            _context.Levels.Add(level);
            return Task.CompletedTask;
        }

        public async Task<bool> LevelExistsAsync(int levelNumber)
        {
            return await _context.Levels.AnyAsync(l => l.LevelNumber == levelNumber);
        }

        public async Task<IEnumerable<Level>> GetLevelsAsync()
        {
            return await _context.Levels.OrderBy(l => l.LevelNumber).ToListAsync();
        }

        public async Task<IEnumerable<Grade>> GetGradesAsync()
        {
            return await _context.Grades
                .Include(g => g.Level)
                .OrderBy(g => g.Level != null ? g.Level.LevelNumber : int.MaxValue)
                .ThenBy(g => g.GradeNumber)
                .ToListAsync();
        }

        public async Task<Grade?> GetGradeByIdAsync(GradeId id)
        {
            return await _context.Grades.Include(g => g.Level).FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task UpdateAsync(Grade grade)
        {
            if (grade == null) throw new ArgumentNullException(nameof(grade));
            var existingGrade = await _context.Grades.Include(g => g.Level).FirstOrDefaultAsync(g => g.Id == grade.Id);
            if (existingGrade == null)
                throw new InvalidOperationException($"Grade with ID {grade.Id} not found.");
            _context.Grades.Update(grade);
        }

        public async Task DeleteAsync(GradeId id)
        {
            var grade = await _context.Grades.FindAsync(id.Value);
            if (grade != null)
                _context.Grades.Remove(grade);
        }

        public async Task<IEnumerable<Grade>> GetGradesByLevelAsync(LevelId levelId)
        {
            return await _context.Grades
                .Include(g => g.Level)
                .Where(g => g.LevelId == levelId)
                .OrderBy(g => g.GradeNumber)
                .ToListAsync();
        }

        public async Task<Level?> GetLevelByIdAsync(LevelId id)
        {
            return await _context.Levels.FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task UpdateLevelAsync(Level level)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            var existingLevel = await _context.Levels.FindAsync(level.Id.Value);
            if (existingLevel == null)
                throw new InvalidOperationException($"Level with ID {level.Id} not found.");
            existingLevel.LevelName = level.LevelName;
            existingLevel.LevelNumber = level.LevelNumber;
            existingLevel.IsActive = level.IsActive;
        }

        public async Task DeleteLevelAsync(LevelId id)
        {
            var level = await _context.Levels.FindAsync(id.Value);
            if (level != null)
            {
                if (await _context.Grades.AnyAsync(g => g.LevelId == id))
                    throw new InvalidOperationException("Cannot delete level that has associated grades.");
                _context.Levels.Remove(level);
            }
        }
    }
}
