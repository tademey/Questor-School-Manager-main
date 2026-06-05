using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Examinations.Attendance;

/// <summary>
/// Records one student's attendance status for a single session date.
/// Child entity of AttendanceSession.
/// </summary>
public class StudentAttendanceEntry
{
    public Guid Id { get; private set; }

    /// <summary>FK back to the owning AttendanceSession.</summary>
    public AttendanceSessionId AttendanceSessionId { get; private set; }

    /// <summary>FK to the Student — stored as raw Guid.</summary>
    public Guid StudentId { get; private set; }

    public AttendanceStatus Status { get; private set; }

    // EF Core constructor
    private StudentAttendanceEntry() { }

    internal static StudentAttendanceEntry Create(Guid sessionId, Guid studentId, AttendanceStatus status)
    {
        return new StudentAttendanceEntry
        {
            Id = Guid.CreateVersion7(),
            AttendanceSessionId = new AttendanceSessionId(sessionId),
            StudentId = studentId,
            Status = status
        };
    }

    internal void UpdateStatus(AttendanceStatus status) => Status = status;
}
