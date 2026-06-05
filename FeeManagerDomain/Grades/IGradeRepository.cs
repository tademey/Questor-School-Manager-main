using System.Collections.Generic;
using System.Threading.Tasks;

namespace FeeManagerDomain.Grades
{
    public interface IGradeRepository
    {
        // Grade methods
        Task AddAsync(Grade grade);
        Task<Grade?> GetGradeByIdAsync(GradeId id);
        Task UpdateAsync(Grade grade);
        Task DeleteAsync(GradeId id);
        Task<bool> GradeExistsAsync(LevelId levelId, int gradeNumber);
        Task<bool> GradeNameExistsAsync(string gradeName);
        Task<bool> GradeNameExistsExcludingCurrentAsync(string gradeName, GradeId excludeGradeId);
        Task<bool> HasStudentsEnrolledAsync(GradeId gradeId);
        Task<IEnumerable<Grade>> GetGradesAsync();
        Task<IEnumerable<Grade>> GetGradesByLevelAsync(LevelId levelId);

        // Level methods
        Task AddLevelAsync(Level level);
        Task<Level?> GetLevelByIdAsync(LevelId id);
        Task UpdateLevelAsync(Level level);
        Task DeleteLevelAsync(LevelId id);
        Task<bool> LevelExistsAsync(int levelNumber);
        Task<IEnumerable<Level>> GetLevelsAsync();
    }
}