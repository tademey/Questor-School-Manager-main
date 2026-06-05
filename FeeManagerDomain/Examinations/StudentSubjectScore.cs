using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Examinations;

/// <summary>
/// Records a single student's class and exam scores for one subject in a term.
/// Child entity of TermScoreSheet.
///
/// ClassScore may be:
///   - A single entered value (when Subject.ExamConfig.HasComponents == false), OR
///   - Computed as the sum of ClassScoreComponentEntry.RawScore values (when HasComponents == true).
///
/// ExamScore is always a single entered value.
///
/// Total = ClassScore + ExamScore (computed in memory; stored on report snapshot).
/// SubjectPosition is set by the TermScoreSheet.ComputeSubjectPositions() method after locking.
/// </summary>
public class StudentSubjectScore
{
    public Guid Id { get; private set; }

    /// <summary>FK back to the owning TermScoreSheet.</summary>
    public TermScoreSheetId TermScoreSheetId { get; private set; }

    /// <summary>FK to the Student — stored as raw Guid.</summary>
    public Guid StudentId { get; private set; }

    /// <summary>
    /// Class/continuous assessment score. Null when not yet entered.
    /// When HasComponents == true, this is overwritten by the sum of component entries.
    /// </summary>
    public decimal? ClassScore { get; private set; }

    /// <summary>Main exam score. Null when not yet entered.</summary>
    public decimal? ExamScore { get; private set; }

    /// <summary>
    /// Subject position (rank) within the class for this subject.
    /// Set by TermScoreSheet.ComputeSubjectPositions() — null until computed.
    /// </summary>
    public int? SubjectPosition { get; private set; }

    /// <summary>Grade letter resolved from the GradeScale. Set during position computation.</summary>
    [MaxLength(10)]
    public string? GradeLetter { get; private set; }

    /// <summary>True when both ClassScore and ExamScore have been entered.</summary>
    public bool IsComplete => ClassScore.HasValue && ExamScore.HasValue;

    /// <summary>Total score. Null until both components are entered.</summary>
    public decimal? Total => IsComplete ? ClassScore!.Value + ExamScore!.Value : null;

    private readonly List<ClassScoreComponentEntry> _componentEntries = new();
    public IReadOnlyCollection<ClassScoreComponentEntry> ComponentEntries => _componentEntries.AsReadOnly();

    // EF Core constructor
    private StudentSubjectScore() { }

    internal static StudentSubjectScore Create(Guid termScoreSheetId, Guid studentId)
    {
        if (termScoreSheetId == Guid.Empty)
            throw new ArgumentException("TermScoreSheetId must be valid.", nameof(termScoreSheetId));
        if (studentId == Guid.Empty)
            throw new ArgumentException("StudentId must be valid.", nameof(studentId));

        return new StudentSubjectScore
        {
            Id = Guid.CreateVersion7(),
            TermScoreSheetId = new TermScoreSheetId(termScoreSheetId),
            StudentId = studentId
        };
    }

    internal void SetDirectScores(decimal? classScore, decimal? examScore)
    {
        ClassScore = classScore;
        ExamScore = examScore;
    }

    internal void SetExamScore(decimal? examScore) => ExamScore = examScore;

    /// <summary>
    /// Updates or creates a component entry. Recalculates the ClassScore from all components.
    /// </summary>
    internal void UpsertComponentEntry(Guid componentDefinitionId, decimal rawScore)
    {
        var existing = _componentEntries.FirstOrDefault(e => e.ComponentDefinitionId == componentDefinitionId);
        if (existing is not null)
            existing.UpdateScore(rawScore);
        else
            _componentEntries.Add(ClassScoreComponentEntry.Create(Id, componentDefinitionId, rawScore));

        // Recompute class score as sum of all component raw scores
        ClassScore = _componentEntries.Sum(e => e.RawScore);
    }

    internal void SetPosition(int position, string? gradeLetter)
    {
        SubjectPosition = position;
        GradeLetter = gradeLetter;
    }
}
