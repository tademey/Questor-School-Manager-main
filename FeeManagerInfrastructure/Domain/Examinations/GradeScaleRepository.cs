using FeeManagerDomain.Examinations;
using FeeManagerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerInfrastructure.Domain.Examinations;

public class GradeScaleRepository : IGradeScaleRepository
{
    private readonly FeeManagerDbContext _context;

    public GradeScaleRepository(FeeManagerDbContext context) =>
        _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<GradeScale?> GetByLevelGroupAsync(LevelGroup levelGroup) =>
        await _context.GradeScales
            .FirstOrDefaultAsync(gs => gs.LevelGroup == levelGroup);

    public async Task<GradeScale?> GetByIdAsync(GradeScaleId id) =>
        await _context.GradeScales.FirstOrDefaultAsync(gs => gs.Id == id);

    public async Task<IEnumerable<GradeScale>> GetAllForTenantAsync() =>
        await _context.GradeScales.OrderBy(gs => gs.LevelGroup).ToListAsync();

    public async Task<GradeScale> AddAsync(GradeScale gradeScale)
    {
        _context.GradeScales.Add(gradeScale);
        return gradeScale;
    }

    public async Task<GradeScale> UpdateAsync(GradeScale gradeScale)
    {
        _context.GradeScales.Update(gradeScale);
        return gradeScale;
    }
}
