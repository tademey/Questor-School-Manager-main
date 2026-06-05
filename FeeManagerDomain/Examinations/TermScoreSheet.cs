using FeeManagerDomain.Common;
using FeeManagerDomain.Common.Events;
using FeeManagerDomain.Examinations.Events;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Examinations;

/// <summary>
/// TermScoreSheet aggregate root.
/// Represents the score entry sheet for one subject × one grade/class × one academic term.
///
/// Lifecycle:
///   Draft → teacher saves scores in progress
///   Submitted → teacher marks entry as complete
///   Locked → admin locks the sheet; positions can now be computed and reports generated
///
/// For Primary/Preschool classes (Level.LevelNumber 1 or 2), the class teacher enters
/// scores for ALL subjects. For JHS/SHS (Level.LevelNumber 3 or 4), a subject teacher
/// enters scores only for their assigned subject(s).
/// </summary>
public class TermScoreSheet : IAggregateRoot
{
    // --- IAggregateRoot ---
    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    public void ClearDomainEvents() => _domainEvents.Clear();
    private void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    // --- Identity ---
    public TermScoreSheetId Id { get; private set; }
    public int TenantId { get; private set; }

    /// <summary>FK to AcademicTerm — stored as raw Guid.</summary>
    public Guid TermId { get; private set; }

    /// <summary>FK to Grade (class) — stored as raw Guid.</summary>
    public Guid GradeId { get; private set; }

    /// <summary>FK to Subject.</summary>
    public Guid SubjectId { get; private set; }

    public ScoreSheetStatus Status { get; private set; }
    public DateTime CreatedDate { get; private set; }
    public DateTime? LastModifiedDate { get; private set; }
    public DateTime? SubmittedDate { get; private set; }
    public DateTime? LockedDate { get; private set; }

    // --- Child scores ---
    private readonly List<StudentSubjectScore> _scores = new();
    public IReadOnlyCollection<StudentSubjectScore> Scores => _scores.AsReadOnly();

    // EF Core constructor
    private TermScoreSheet() { }

    // --- Factory ---
    public static TermScoreSheet Create(int tenantId, Guid termId, Guid gradeId, Guid subjectId)
    {
        if (tenantId <= 0)
            throw new ArgumentException("TenantId must be positive.", nameof(tenantId));
        if (termId == Guid.Empty)
            throw new ArgumentException("TermId must be valid.", nameof(termId));
        if (gradeId == Guid.Empty)
            throw new ArgumentException("GradeId must be valid.", nameof(gradeId));
        if (subjectId == Guid.Empty)
            throw new ArgumentException("SubjectId must be valid.", nameof(subjectId));

        return new TermScoreSheet
        {
            Id = TermScoreSheetId.New(),
            TenantId = tenantId,
            TermId = termId,
            GradeId = gradeId,
            SubjectId = subjectId,
            Status = ScoreSheetStatus.Draft,
            CreatedDate = DateTime.UtcNow
        };
    }

    // --- Domain Methods ---

    /// <summary>
    /// Upserts scores for a list of students. Can be called multiple times (save progress).
    /// Rejected if the sheet is Locked.
    /// </summary>
    /// <param name="studentScores">
    /// Each entry: (studentId, classScore or null, examScore or null,
    ///              componentEntries: list of (componentDefId, rawScore) — only used when HasComponents == true).
    /// </param>
    public void SaveScores(
        IEnumerable<(Guid studentId, decimal? classScore, decimal? examScore, IEnumerable<(Guid componentDefId, decimal rawScore)>? componentEntries)> studentScores,
        bool hasComponents)
    {
        if (Status == ScoreSheetStatus.Locked)
            throw new InvalidOperationException("Cannot modify a locked score sheet.");

        foreach (var (studentId, classScore, examScore, componentEntries) in studentScores)
        {
            var existing = _scores.FirstOrDefault(s => s.StudentId == studentId);
            if (existing is null)
            {
                existing = StudentSubjectScore.Create(Id.Value, studentId);
                _scores.Add(existing);
            }

            if (hasComponents && componentEntries is not null)
            {
                foreach (var (componentDefId, rawScore) in componentEntries)
                    existing.UpsertComponentEntry(componentDefId, rawScore);

                existing.SetExamScore(examScore);
            }
            else
            {
                existing.SetDirectScores(classScore, examScore);
            }
        }

        LastModifiedDate = DateTime.UtcNow;
    }

    /// <summary>
    /// Teacher marks the score sheet as fully entered. Transitions Draft → Submitted.
    /// </summary>
    public void Submit()
    {
        if (Status == ScoreSheetStatus.Locked)
            throw new InvalidOperationException("Cannot submit an already-locked score sheet.");

        Status = ScoreSheetStatus.Submitted;
        SubmittedDate = DateTime.UtcNow;
        LastModifiedDate = DateTime.UtcNow;

        AddDomainEvent(new ScoreSheetSubmittedEvent(Id.Value, GradeId, SubjectId, TermId, TenantId));
    }

    /// <summary>
    /// Admin locks the sheet. Transitions to Locked and computes subject-level positions.
    /// </summary>
    public void Lock(GradeScale gradeScale, decimal subjectTotalMaxMark)
    {
        if (Status == ScoreSheetStatus.Locked)
            throw new InvalidOperationException("Score sheet is already locked.");

        ComputeSubjectPositions(gradeScale, subjectTotalMaxMark);

        Status = ScoreSheetStatus.Locked;
        LockedDate = DateTime.UtcNow;
        LastModifiedDate = DateTime.UtcNow;

        AddDomainEvent(new ScoreSheetLockedEvent(Id.Value, GradeId, SubjectId, TermId, TenantId));
    }

    /// <summary>
    /// Admin unlocks the sheet (e.g. to allow corrections). Positions are cleared.
    /// </summary>
    public void Unlock()
    {
        if (Status != ScoreSheetStatus.Locked)
            throw new InvalidOperationException("Only locked sheets can be unlocked.");

        // Clear computed positions
        foreach (var score in _scores)
            score.SetPosition(0, null);

        Status = ScoreSheetStatus.Submitted;
        LockedDate = null;
        LastModifiedDate = DateTime.UtcNow;
    }

    /// <summary>
    /// Returns a count of students who have both class and exam scores entered.
    /// Useful for showing entry progress.
    /// </summary>
    public int CompletedScoreCount => _scores.Count(s => s.IsComplete);

    /// <summary>
    /// Computes and sets the subject position for every student using standard ranking
    /// (e.g. two students tied at 1st means next rank is 3rd, not 2nd).
    /// Also applies the GradeScale to assign GradeLetters.
    /// </summary>
    private void ComputeSubjectPositions(GradeScale gradeScale, decimal subjectTotalMaxMark)
    {
        var completed = _scores
            .Where(s => s.Total.HasValue)
            .OrderByDescending(s => s.Total!.Value)
            .ToList();

        int rank = 1;
        for (int i = 0; i < completed.Count; i++)
        {
            if (i > 0 && completed[i].Total != completed[i - 1].Total)
                rank = i + 1;

            var gradeLetter = gradeScale.ApplyToScore(completed[i].Total!.Value, subjectTotalMaxMark);
            completed[i].SetPosition(rank, gradeLetter);
        }
    }
}
