namespace FeeManagerDomain.Examinations;

public interface IStudentTermReportRepository
{
    Task<StudentTermReport?> GetByIdAsync(StudentTermReportId id);

    /// <summary>Gets the report for a specific student in a specific term.</summary>
    Task<StudentTermReport?> GetForStudentTermAsync(Guid studentId, Guid termId);

    /// <summary>Gets all reports for a grade in a term.</summary>
    Task<IEnumerable<StudentTermReport>> GetAllForGradeTermAsync(Guid gradeId, Guid termId);

    /// <summary>Gets all reports for a student across all terms (for historical report access).</summary>
    Task<IEnumerable<StudentTermReport>> GetAllForStudentAsync(Guid studentId);

    Task<StudentTermReport> AddAsync(StudentTermReport report);
    Task<StudentTermReport> UpdateAsync(StudentTermReport report);

    /// <summary>
    /// Adds a new report or updates the existing one for the same student+term.
    /// Used by GenerateClassTermReportsCommand to idempotently regenerate reports.
    /// </summary>
    Task<StudentTermReport> UpsertAsync(StudentTermReport report);
}
