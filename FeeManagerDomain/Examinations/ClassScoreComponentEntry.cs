using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Examinations;

/// <summary>
/// Records a student's score on one component of the class/continuous assessment
/// for a subject in a term. Only present when SubjectExamConfig.HasComponents == true.
/// Child of StudentSubjectScore.
/// </summary>
public class ClassScoreComponentEntry
{
    public Guid Id { get; private set; }

    /// <summary>FK back to the owning StudentSubjectScore.</summary>
    public Guid StudentSubjectScoreId { get; private set; }

    /// <summary>FK to the ClassScoreComponentDef that defines this component.</summary>
    public Guid ComponentDefinitionId { get; private set; }

    /// <summary>Raw marks scored by the student for this component.</summary>
    public decimal RawScore { get; private set; }

    // EF Core constructor
    private ClassScoreComponentEntry() { }

    internal static ClassScoreComponentEntry Create(
        Guid studentSubjectScoreId,
        Guid componentDefinitionId,
        decimal rawScore)
    {
        return new ClassScoreComponentEntry
        {
            Id = Guid.CreateVersion7(),
            StudentSubjectScoreId = studentSubjectScoreId,
            ComponentDefinitionId = componentDefinitionId,
            RawScore = rawScore
        };
    }

    internal void UpdateScore(decimal rawScore) => RawScore = rawScore;
}
