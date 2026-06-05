namespace FeeManagerDomain.Examinations;

public interface ISubjectRepository
{
    Task<Subject?> GetByIdAsync(SubjectId id);
    Task<IEnumerable<Subject>> GetAllForTenantAsync();
    Task<IEnumerable<Subject>> GetByLevelGroupAsync(LevelGroup levelGroup);
    Task<IEnumerable<Subject>> GetCoreSubjectsForLevelGroupAsync(LevelGroup levelGroup);
    Task<Subject> AddAsync(Subject subject);
    Task<Subject> UpdateAsync(Subject subject);
    Task<bool> CodeExistsAsync(string code, LevelGroup levelGroup, SubjectId? excludeId = null);
}
