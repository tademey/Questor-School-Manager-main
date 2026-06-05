using FeeManagerDomain.Examinations;
using FeeManagerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerInfrastructure.Domain.Examinations;

public class StudentTermReportRepository : IStudentTermReportRepository
{
    private readonly FeeManagerDbContext _context;

    public StudentTermReportRepository(FeeManagerDbContext context) =>
        _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<StudentTermReport?> GetByIdAsync(StudentTermReportId id) =>
        await _context.StudentTermReports.FirstOrDefaultAsync(r => r.Id == id);

    public async Task<StudentTermReport?> GetForStudentTermAsync(Guid studentId, Guid termId) =>
        await _context.StudentTermReports
            .FirstOrDefaultAsync(r => r.StudentId == studentId && r.TermId == termId);

    public async Task<IEnumerable<StudentTermReport>> GetAllForGradeTermAsync(Guid gradeId, Guid termId) =>
        await _context.StudentTermReports
            .Where(r => r.GradeId == gradeId && r.TermId == termId)
            .OrderBy(r => r.StudentName)
            .ToListAsync();

    public async Task<IEnumerable<StudentTermReport>> GetAllForStudentAsync(Guid studentId) =>
        await _context.StudentTermReports
            .Where(r => r.StudentId == studentId)
            .OrderByDescending(r => r.TermId)
            .ToListAsync();

    public async Task<StudentTermReport> AddAsync(StudentTermReport report)
    {
        _context.StudentTermReports.Add(report);
        return report;
    }

    public async Task<StudentTermReport> UpdateAsync(StudentTermReport report)
    {
        _context.StudentTermReports.Update(report);
        return report;
    }

    public async Task<StudentTermReport> UpsertAsync(StudentTermReport report)
    {
        var existing = await GetForStudentTermAsync(report.StudentId, report.TermId);
        if (existing is null)
        {
            _context.StudentTermReports.Add(report);
            return report;
        }

        // Replace the existing entity with the updated one
        _context.Entry(existing).State = EntityState.Detached;
        _context.StudentTermReports.Update(report);
        return report;
    }
}
