using FeeManagerDomain.Common;
using FeeManagerDomain.Common.Events;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Examinations.Attendance;

/// <summary>
/// AttendanceSession aggregate root.
/// Represents the attendance register for a specific class on a specific date.
/// Attendance is taken per day; one session = one class × one date.
/// </summary>
public class AttendanceSession : IAggregateRoot
{
    // --- IAggregateRoot ---
    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    public void ClearDomainEvents() => _domainEvents.Clear();
    private void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    // --- Identity ---
    public AttendanceSessionId Id { get; private set; }
    public int TenantId { get; private set; }

    /// <summary>FK to Grade (class) — raw Guid.</summary>
    public Guid GradeId { get; private set; }

    /// <summary>FK to AcademicTerm — raw Guid. Determines which term the session belongs to.</summary>
    public Guid TermId { get; private set; }

    /// <summary>The calendar date of this session (UTC, time portion is zero).</summary>
    public DateTime SessionDate { get; private set; }

    /// <summary>FK to the Staff member who recorded the attendance — raw Guid.</summary>
    public Guid RecordedByStaffId { get; private set; }

    public DateTime RecordedDate { get; private set; }
    public DateTime? LastModifiedDate { get; private set; }

    // --- Entries ---
    private readonly List<StudentAttendanceEntry> _entries = new();
    public IReadOnlyCollection<StudentAttendanceEntry> Entries => _entries.AsReadOnly();

    // Computed helpers
    public int PresentCount => _entries.Count(e => e.Status == AttendanceStatus.Present);
    public int AbsentCount => _entries.Count(e => e.Status == AttendanceStatus.Absent);
    public int ExcusedCount => _entries.Count(e => e.Status == AttendanceStatus.Excused);

    // EF Core constructor
    private AttendanceSession() { }

    // --- Factory ---
    public static AttendanceSession Create(
        int tenantId,
        Guid gradeId,
        Guid termId,
        DateTime sessionDate,
        Guid recordedByStaffId)
    {
        if (tenantId <= 0)
            throw new ArgumentException("TenantId must be positive.", nameof(tenantId));
        if (gradeId == Guid.Empty)
            throw new ArgumentException("GradeId must be valid.", nameof(gradeId));
        if (termId == Guid.Empty)
            throw new ArgumentException("TermId must be valid.", nameof(termId));
        if (recordedByStaffId == Guid.Empty)
            throw new ArgumentException("RecordedByStaffId must be valid.", nameof(recordedByStaffId));

        return new AttendanceSession
        {
            Id = AttendanceSessionId.New(),
            TenantId = tenantId,
            GradeId = gradeId,
            TermId = termId,
            SessionDate = DateTime.SpecifyKind(sessionDate.Date, DateTimeKind.Utc),
            RecordedByStaffId = recordedByStaffId,
            RecordedDate = DateTime.UtcNow
        };
    }

    // --- Domain Methods ---

    /// <summary>
    /// Records or updates attendance for a batch of students.
    /// Upserts each entry — safe to call multiple times for corrections.
    /// </summary>
    public void RecordAttendance(IEnumerable<(Guid studentId, AttendanceStatus status)> attendanceData)
    {
        foreach (var (studentId, status) in attendanceData)
        {
            var existing = _entries.FirstOrDefault(e => e.StudentId == studentId);
            if (existing is not null)
                existing.UpdateStatus(status);
            else
                _entries.Add(StudentAttendanceEntry.Create(Id.Value, studentId, status));
        }

        LastModifiedDate = DateTime.UtcNow;
    }
}
