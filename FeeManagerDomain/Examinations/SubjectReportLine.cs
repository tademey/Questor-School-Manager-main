using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Examinations;

/// <summary>
/// A single subject line in a student's terminal report snapshot.
/// Stores the computed scores, grade letter, and subject position for one subject.
/// Child entity of StudentTermReport.
/// </summary>
public class SubjectReportLine
{
    public Guid Id { get; private set; }

    /// <summary>FK back to the owning StudentTermReport.</summary>
    public StudentTermReportId StudentTermReportId { get; private set; }

    /// <summary>FK to the Subject (stored as raw Guid for portability in snapshots).</summary>
    public Guid SubjectId { get; private set; }

    [Required, MaxLength(150)]
    public string SubjectName { get; private set; } = string.Empty;

    [Required, MaxLength(20)]
    public string SubjectCode { get; private set; } = string.Empty;

    public int SortOrder { get; private set; }

    /// <summary>Class/CA score achieved (may be null if not entered).</summary>
    public decimal? ClassScore { get; private set; }

    /// <summary>Exam score achieved (may be null if not entered).</summary>
    public decimal? ExamScore { get; private set; }

    /// <summary>Total score (ClassScore + ExamScore). Null if either component is missing.</summary>
    public decimal? Total { get; private set; }

    [MaxLength(10)]
    public string? GradeLetter { get; private set; }

    [MaxLength(100)]
    public string? GradeRemarks { get; private set; }

    /// <summary>Student's position in the class for this subject specifically.</summary>
    public int? SubjectPosition { get; private set; }

    // EF Core constructor
    private SubjectReportLine() { }

    internal static SubjectReportLine Create(
        Guid studentTermReportId,
        Guid subjectId,
        string subjectName,
        string subjectCode,
        int sortOrder,
        decimal? classScore,
        decimal? examScore,
        decimal? total,
        string? gradeLetter,
        string? gradeRemarks,
        int? subjectPosition)
    {
        if (studentTermReportId == Guid.Empty)
            throw new ArgumentException("StudentTermReportId must be valid.", nameof(studentTermReportId));

        return new SubjectReportLine
        {
            Id = Guid.CreateVersion7(),
            StudentTermReportId = new StudentTermReportId(studentTermReportId),
            SubjectId = subjectId,
            SubjectName = subjectName,
            SubjectCode = subjectCode,
            SortOrder = sortOrder,
            ClassScore = classScore,
            ExamScore = examScore,
            Total = total,
            GradeLetter = gradeLetter,
            GradeRemarks = gradeRemarks,
            SubjectPosition = subjectPosition
        };
    }
}
