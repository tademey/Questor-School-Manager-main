using FeeManagerDomain.Examinations;
using FeeManagerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerInfrastructure.Domain.Examinations;

public class GradeSubjectAssignmentRepository : IGradeSubjectAssignmentRepository
{
    private readonly FeeManagerDbContext _context;

    public GradeSubjectAssignmentRepository(FeeManagerDbContext context) =>
        _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<IEnumerable<GradeSubjectAssignment>> GetByGradeIdAsync(Guid gradeId) =>
        await _context.GradeSubjectAssignments.Where(a => a.GradeId == gradeId).ToListAsync();

    public async Task<IEnumerable<GradeSubjectAssignment>> GetBySubjectIdAsync(Guid subjectId) =>
        await _context.GradeSubjectAssignments.Where(a => a.SubjectId == subjectId).ToListAsync();

    public async Task<GradeSubjectAssignment?> GetByGradeAndSubjectAsync(Guid gradeId, Guid subjectId) =>
        await _context.GradeSubjectAssignments
            .FirstOrDefaultAsync(a => a.GradeId == gradeId && a.SubjectId == subjectId);

    public async Task<GradeSubjectAssignment> AddAsync(GradeSubjectAssignment assignment)
    {
        _context.GradeSubjectAssignments.Add(assignment);
        return assignment;
    }

    public async Task<bool> DeleteAsync(Guid gradeId, Guid subjectId)
    {
        var existing = await GetByGradeAndSubjectAsync(gradeId, subjectId);
        if (existing is null) return false;
        _context.GradeSubjectAssignments.Remove(existing);
        return true;
    }
}
