using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Examinations;

/// <summary>
/// Links an elective Subject to a specific Grade/class.
/// Core subjects are available to all classes in the level group without this link.
/// Created and managed by admins/managers via the examination setup portal.
/// </summary>
public class GradeSubjectAssignment
{
    public Guid Id { get; private set; }
    public int TenantId { get; private set; }

    /// <summary>FK to the Grade (class) — stored as raw Guid to match the GradeAssignment pattern.</summary>
    public Guid GradeId { get; private set; }

    /// <summary>FK to the Subject being assigned as an elective to this class.</summary>
    public Guid SubjectId { get; private set; }

    public DateTime AssignedDate { get; private set; }

    // EF Core constructor
    private GradeSubjectAssignment() { }

    public static GradeSubjectAssignment Assign(Guid gradeId, Guid subjectId, int tenantId)
    {
        if (gradeId == Guid.Empty)
            throw new ArgumentException("GradeId must be valid.", nameof(gradeId));
        if (subjectId == Guid.Empty)
            throw new ArgumentException("SubjectId must be valid.", nameof(subjectId));
        if (tenantId <= 0)
            throw new ArgumentException("TenantId must be positive.", nameof(tenantId));

        return new GradeSubjectAssignment
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            GradeId = gradeId,
            SubjectId = subjectId,
            AssignedDate = DateTime.UtcNow
        };
    }
}
