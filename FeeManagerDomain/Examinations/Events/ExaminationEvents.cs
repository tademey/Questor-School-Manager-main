using FeeManagerDomain.Common.Events;
using MediatR;

namespace FeeManagerDomain.Examinations.Events;

/// <summary>
/// Raised when a teacher submits a score sheet (marks entry as complete).
/// </summary>
public class ScoreSheetSubmittedEvent : DomainEvent, INotification
{
    public Guid TermScoreSheetId { get; }
    public Guid GradeId { get; }
    public Guid SubjectId { get; }
    public Guid TermId { get; }
    public int TenantId { get; }

    public ScoreSheetSubmittedEvent(Guid termScoreSheetId, Guid gradeId, Guid subjectId, Guid termId, int tenantId)
    {
        TermScoreSheetId = termScoreSheetId;
        GradeId = gradeId;
        SubjectId = subjectId;
        TermId = termId;
        TenantId = tenantId;
    }
}

/// <summary>
/// Raised when an admin locks a score sheet (scores are final; positions computed).
/// </summary>
public class ScoreSheetLockedEvent : DomainEvent, INotification
{
    public Guid TermScoreSheetId { get; }
    public Guid GradeId { get; }
    public Guid SubjectId { get; }
    public Guid TermId { get; }
    public int TenantId { get; }

    public ScoreSheetLockedEvent(Guid termScoreSheetId, Guid gradeId, Guid subjectId, Guid termId, int tenantId)
    {
        TermScoreSheetId = termScoreSheetId;
        GradeId = gradeId;
        SubjectId = subjectId;
        TermId = termId;
        TenantId = tenantId;
    }
}

/// <summary>
/// Raised when a StudentTermReport is generated or regenerated for a student.
/// </summary>
public class ReportGeneratedEvent : DomainEvent, INotification
{
    public Guid StudentTermReportId { get; }
    public Guid StudentId { get; }
    public Guid TermId { get; }
    public Guid GradeId { get; }
    public int TenantId { get; }

    public ReportGeneratedEvent(Guid studentTermReportId, Guid studentId, Guid termId, Guid gradeId, int tenantId)
    {
        StudentTermReportId = studentTermReportId;
        StudentId = studentId;
        TermId = termId;
        GradeId = gradeId;
        TenantId = tenantId;
    }
}
