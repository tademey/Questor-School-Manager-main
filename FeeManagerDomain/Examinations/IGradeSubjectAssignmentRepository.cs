namespace FeeManagerDomain.Examinations;

public interface IGradeSubjectAssignmentRepository
{
    /// <summary>Returns all elective subjects assigned to a specific grade.</summary>
    Task<IEnumerable<GradeSubjectAssignment>> GetByGradeIdAsync(Guid gradeId);

    /// <summary>Returns all grade assignments for a specific subject.</summary>
    Task<IEnumerable<GradeSubjectAssignment>> GetBySubjectIdAsync(Guid subjectId);

    Task<GradeSubjectAssignment?> GetByGradeAndSubjectAsync(Guid gradeId, Guid subjectId);
    Task<GradeSubjectAssignment> AddAsync(GradeSubjectAssignment assignment);
    Task<bool> DeleteAsync(Guid gradeId, Guid subjectId);
}
