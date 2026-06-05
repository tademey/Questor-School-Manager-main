namespace FeeManagerDomain.Examinations.Attendance;

public interface IAttendanceSessionRepository
{
    Task<AttendanceSession?> GetByIdAsync(AttendanceSessionId id);

    /// <summary>Gets the attendance session for a class on a specific date.</summary>
    Task<AttendanceSession?> GetByGradeAndDateAsync(Guid gradeId, DateTime sessionDate);

    /// <summary>Gets all sessions for a grade within a term.</summary>
    Task<IEnumerable<AttendanceSession>> GetAllForGradeTermAsync(Guid gradeId, Guid termId);

    /// <summary>
    /// Returns summary counts (present, absent, excused) aggregated per student for a term.
    /// Used for populating report card attendance totals.
    /// </summary>
    Task<IEnumerable<(Guid studentId, int daysPresent, int daysAbsent, int daysExcused, int totalSessions)>>
        GetTermAttendanceSummaryAsync(Guid gradeId, Guid termId);

    Task<AttendanceSession> AddAsync(AttendanceSession session);
    Task<AttendanceSession> UpdateAsync(AttendanceSession session);
}
