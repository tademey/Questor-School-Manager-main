namespace FeeManagerDomain.Examinations;

public interface ITermScoreSheetRepository
{
    Task<TermScoreSheet?> GetByIdAsync(TermScoreSheetId id);

    /// <summary>Gets the score sheet for a specific grade + subject + term combination.</summary>
    Task<TermScoreSheet?> GetByGradeSubjectTermAsync(Guid gradeId, Guid subjectId, Guid termId);

    /// <summary>Gets all score sheets for a grade in a term (one per subject assigned to the class).</summary>
    Task<IEnumerable<TermScoreSheet>> GetAllForGradeTermAsync(Guid gradeId, Guid termId);

    /// <summary>Gets all locked score sheets for a grade in a term (ready for report generation).</summary>
    Task<IEnumerable<TermScoreSheet>> GetLockedForGradeTermAsync(Guid gradeId, Guid termId);

    Task<TermScoreSheet> AddAsync(TermScoreSheet scoreSheet);
    Task<TermScoreSheet> UpdateAsync(TermScoreSheet scoreSheet);
}
