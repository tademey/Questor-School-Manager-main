using FeeManagerDomain.Examinations;
using FeeManagerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerInfrastructure.Domain.Examinations;

public class SubjectTeacherAssignmentRepository : ISubjectTeacherAssignmentRepository
{
    private readonly FeeManagerDbContext _context;

    public SubjectTeacherAssignmentRepository(FeeManagerDbContext context) =>
        _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<IEnumerable<SubjectTeacherAssignment>> GetByStaffAndTermAsync(Guid staffId, Guid termId) =>
        await _context.SubjectTeacherAssignments
            .Where(a => a.StaffId == staffId && a.TermId == termId && a.IsActive)
            .ToListAsync();

    public async Task<IEnumerable<SubjectTeacherAssignment>> GetByGradeAndTermAsync(Guid gradeId, Guid termId) =>
        await _context.SubjectTeacherAssignments
            .Where(a => a.GradeId == gradeId && a.TermId == termId && a.IsActive)
            .ToListAsync();

    public async Task<SubjectTeacherAssignment?> GetByStaffGradeSubjectTermAsync(
        Guid staffId, Guid gradeId, Guid subjectId, Guid termId) =>
        await _context.SubjectTeacherAssignments
            .FirstOrDefaultAsync(a =>
                a.StaffId == staffId &&
                a.GradeId == gradeId &&
                a.SubjectId == subjectId &&
                a.TermId == termId &&
                a.IsActive);

    public async Task<SubjectTeacherAssignment> AddAsync(SubjectTeacherAssignment assignment)
    {
        _context.SubjectTeacherAssignments.Add(assignment);
        return assignment;
    }

    public async Task<SubjectTeacherAssignment> UpdateAsync(SubjectTeacherAssignment assignment)
    {
        _context.SubjectTeacherAssignments.Update(assignment);
        return assignment;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _context.SubjectTeacherAssignments.FindAsync(id);
        if (existing is null) return false;
        _context.SubjectTeacherAssignments.Remove(existing);
        return true;
    }
}
