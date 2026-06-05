namespace FeeManagerDomain.Examinations;

public interface ISubjectTeacherAssignmentRepository
{
    /// <summary>Gets all active assignments for a staff member for a given term.</summary>
    Task<IEnumerable<SubjectTeacherAssignment>> GetByStaffAndTermAsync(Guid staffId, Guid termId);

    /// <summary>Gets all active assignments for a grade and term (all subject teachers for a class).</summary>
    Task<IEnumerable<SubjectTeacherAssignment>> GetByGradeAndTermAsync(Guid gradeId, Guid termId);

    /// <summary>Gets the specific assignment linking a teacher to a subject in a class for a term.</summary>
    Task<SubjectTeacherAssignment?> GetByStaffGradeSubjectTermAsync(Guid staffId, Guid gradeId, Guid subjectId, Guid termId);

    Task<SubjectTeacherAssignment> AddAsync(SubjectTeacherAssignment assignment);
    Task<SubjectTeacherAssignment> UpdateAsync(SubjectTeacherAssignment assignment);
    Task<bool> DeleteAsync(Guid id);
}
