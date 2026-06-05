using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Examinations;

/// <summary>
/// Links a teaching staff member to a specific subject in a specific grade for a specific term.
/// Used for JHS and SHS (LevelNumber 3 and 4) where subject teachers each handle one subject
/// across multiple classes.
///
/// For Primary/Preschool (LevelNumber 1 and 2) the class teacher model is used instead —
/// a teacher with IsClassTeacher=true on their GradeAssignment may enter all subjects for
/// their class without a SubjectTeacherAssignment row.
/// </summary>
public class SubjectTeacherAssignment
{
    public Guid Id { get; private set; }
    public int TenantId { get; private set; }

    /// <summary>FK to Staff — stored as raw Guid.</summary>
    public Guid StaffId { get; private set; }

    /// <summary>FK to Grade (class) — stored as raw Guid to match GradeAssignment pattern.</summary>
    public Guid GradeId { get; private set; }

    /// <summary>FK to Subject.</summary>
    public Guid SubjectId { get; private set; }

    /// <summary>FK to AcademicTerm — stored as raw Guid.</summary>
    public Guid TermId { get; private set; }

    public DateTime AssignedDate { get; private set; }
    public bool IsActive { get; private set; }

    // EF Core constructor
    private SubjectTeacherAssignment() { }

    public static SubjectTeacherAssignment Assign(
        Guid staffId,
        Guid gradeId,
        Guid subjectId,
        Guid termId,
        int tenantId)
    {
        if (staffId == Guid.Empty)
            throw new ArgumentException("StaffId must be valid.", nameof(staffId));
        if (gradeId == Guid.Empty)
            throw new ArgumentException("GradeId must be valid.", nameof(gradeId));
        if (subjectId == Guid.Empty)
            throw new ArgumentException("SubjectId must be valid.", nameof(subjectId));
        if (termId == Guid.Empty)
            throw new ArgumentException("TermId must be valid.", nameof(termId));
        if (tenantId <= 0)
            throw new ArgumentException("TenantId must be positive.", nameof(tenantId));

        return new SubjectTeacherAssignment
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            StaffId = staffId,
            GradeId = gradeId,
            SubjectId = subjectId,
            TermId = termId,
            AssignedDate = DateTime.UtcNow,
            IsActive = true
        };
    }

    public void Deactivate() => IsActive = false;
    public void Reactivate() => IsActive = true;
}
