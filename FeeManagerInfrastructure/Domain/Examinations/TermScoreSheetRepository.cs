using FeeManagerDomain.Examinations;
using FeeManagerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerInfrastructure.Domain.Examinations;

public class TermScoreSheetRepository : ITermScoreSheetRepository
{
    private readonly FeeManagerDbContext _context;

    public TermScoreSheetRepository(FeeManagerDbContext context) =>
        _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<TermScoreSheet?> GetByIdAsync(TermScoreSheetId id) =>
        await _context.TermScoreSheets
            .FirstOrDefaultAsync(t => t.Id == id);

    public async Task<TermScoreSheet?> GetByGradeSubjectTermAsync(Guid gradeId, Guid subjectId, Guid termId) =>
        await _context.TermScoreSheets
            .FirstOrDefaultAsync(t =>
                t.GradeId == gradeId &&
                t.SubjectId == subjectId &&
                t.TermId == termId);

    public async Task<IEnumerable<TermScoreSheet>> GetAllForGradeTermAsync(Guid gradeId, Guid termId) =>
        await _context.TermScoreSheets
            .Where(t => t.GradeId == gradeId && t.TermId == termId)
            .ToListAsync();

    public async Task<IEnumerable<TermScoreSheet>> GetLockedForGradeTermAsync(Guid gradeId, Guid termId) =>
        await _context.TermScoreSheets
            .Where(t => t.GradeId == gradeId && t.TermId == termId && t.Status == ScoreSheetStatus.Locked)
            .ToListAsync();

    public async Task<TermScoreSheet> AddAsync(TermScoreSheet scoreSheet)
    {
        _context.TermScoreSheets.Add(scoreSheet);
        return scoreSheet;
    }

    public async Task<TermScoreSheet> UpdateAsync(TermScoreSheet scoreSheet)
    {
        _context.TermScoreSheets.Update(scoreSheet);
        return scoreSheet;
    }
}
