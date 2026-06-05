using FeeManagerDomain.Examinations;
using FeeManagerDomain.Examinations.Attendance;
using FeeManagerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerInfrastructure.Domain.Examinations;

public class AttendanceSessionRepository : IAttendanceSessionRepository
{
    private readonly FeeManagerDbContext _context;

    public AttendanceSessionRepository(FeeManagerDbContext context) =>
        _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<AttendanceSession?> GetByIdAsync(AttendanceSessionId id) =>
        await _context.AttendanceSessions.FirstOrDefaultAsync(a => a.Id == id);

    public async Task<AttendanceSession?> GetByGradeAndDateAsync(Guid gradeId, DateTime sessionDate)
    {
        var dateOnly = DateTime.SpecifyKind(sessionDate.Date, DateTimeKind.Utc);
        return await _context.AttendanceSessions
            .FirstOrDefaultAsync(a => a.GradeId == gradeId && a.SessionDate == dateOnly);
    }

    public async Task<IEnumerable<AttendanceSession>> GetAllForGradeTermAsync(Guid gradeId, Guid termId) =>
        await _context.AttendanceSessions
            .Where(a => a.GradeId == gradeId && a.TermId == termId)
            .OrderBy(a => a.SessionDate)
            .ToListAsync();

    public async Task<IEnumerable<(Guid studentId, int daysPresent, int daysAbsent, int daysExcused, int totalSessions)>>
        GetTermAttendanceSummaryAsync(Guid gradeId, Guid termId)
    {
        // Load all sessions for the term
        var sessions = await _context.AttendanceSessions
            .Where(a => a.GradeId == gradeId && a.TermId == termId)
            .ToListAsync();

        int totalSessions = sessions.Count;

        var grouped = sessions
            .SelectMany(s => s.Entries)
            .GroupBy(e => e.StudentId)
            .Select(g => (
                studentId: g.Key,
                daysPresent: g.Count(e => e.Status == AttendanceStatus.Present),
                daysAbsent: g.Count(e => e.Status == AttendanceStatus.Absent),
                daysExcused: g.Count(e => e.Status == AttendanceStatus.Excused),
                totalSessions: totalSessions
            ));

        return grouped;
    }

    public async Task<AttendanceSession> AddAsync(AttendanceSession session)
    {
        _context.AttendanceSessions.Add(session);
        return session;
    }

    public async Task<AttendanceSession> UpdateAsync(AttendanceSession session)
    {
        _context.AttendanceSessions.Update(session);
        return session;
    }
}
