using FeeManagerDomain.Examinations;
using FeeManagerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerInfrastructure.Domain.Examinations;

public class SubjectRepository : ISubjectRepository
{
    private readonly FeeManagerDbContext _context;

    public SubjectRepository(FeeManagerDbContext context) =>
        _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<Subject?> GetByIdAsync(SubjectId id) =>
        await _context.Subjects.FirstOrDefaultAsync(s => s.Id == id);

    public async Task<IEnumerable<Subject>> GetAllForTenantAsync() =>
        await _context.Subjects.OrderBy(s => s.LevelGroup).ThenBy(s => s.SortOrder).ToListAsync();

    public async Task<IEnumerable<Subject>> GetByLevelGroupAsync(LevelGroup levelGroup) =>
        await _context.Subjects
            .Where(s => s.LevelGroup == levelGroup)
            .OrderBy(s => s.SortOrder)
            .ToListAsync();

    public async Task<IEnumerable<Subject>> GetCoreSubjectsForLevelGroupAsync(LevelGroup levelGroup) =>
        await _context.Subjects
            .Where(s => s.LevelGroup == levelGroup && s.IsCore && s.IsActive)
            .OrderBy(s => s.SortOrder)
            .ToListAsync();

    public async Task<Subject> AddAsync(Subject subject)
    {
        _context.Subjects.Add(subject);
        return subject;
    }

    public async Task<Subject> UpdateAsync(Subject subject)
    {
        _context.Subjects.Update(subject);
        return subject;
    }

    public async Task<bool> CodeExistsAsync(string code, LevelGroup levelGroup, SubjectId? excludeId = null)
    {
        var query = _context.Subjects
            .Where(s => s.Code == code.ToUpperInvariant() && s.LevelGroup == levelGroup);

        if (excludeId.HasValue)
            query = query.Where(s => s.Id != excludeId.Value);

        return await query.AnyAsync();
    }
}
