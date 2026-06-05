namespace FeeManagerDomain.Examinations;

public interface IGradeScaleRepository
{
    Task<GradeScale?> GetByLevelGroupAsync(LevelGroup levelGroup);
    Task<GradeScale?> GetByIdAsync(GradeScaleId id);
    Task<IEnumerable<GradeScale>> GetAllForTenantAsync();
    Task<GradeScale> AddAsync(GradeScale gradeScale);
    Task<GradeScale> UpdateAsync(GradeScale gradeScale);
}
