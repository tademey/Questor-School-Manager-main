using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Examinations;

/// <summary>
/// Defines one component of the class/continuous assessment score for a subject.
/// Example: a subject with HasComponents=true might have three components —
/// "Test 1" (10 marks), "Test 2" (10 marks), "Test 3" (10 marks) summing to 30 marks.
/// Owned collection on Subject.
/// </summary>
public class ClassScoreComponentDef
{
    public Guid Id { get; private set; }

    /// <summary>FK back to the owning Subject.</summary>
    public SubjectId SubjectId { get; private set; }

    [Required, MaxLength(100)]
    public string Name { get; private set; } = string.Empty;

    /// <summary>Maximum raw mark for this component (e.g. 10).</summary>
    public decimal MaxMark { get; private set; }

    /// <summary>Display order on the score entry form.</summary>
    public int SortOrder { get; private set; }

    // EF Core constructor
    private ClassScoreComponentDef() { }

    public static ClassScoreComponentDef Create(Guid subjectId, string name, decimal maxMark, int sortOrder)
    {
        if (subjectId == Guid.Empty)
            throw new ArgumentException("SubjectId must be valid.", nameof(subjectId));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Component name cannot be empty.", nameof(name));
        if (maxMark <= 0)
            throw new ArgumentException("MaxMark must be positive.", nameof(maxMark));

        return new ClassScoreComponentDef
        {
            Id = Guid.CreateVersion7(),
            SubjectId = new SubjectId(subjectId),
            Name = name.Trim(),
            MaxMark = maxMark,
            SortOrder = sortOrder
        };
    }

    internal void Update(string name, decimal maxMark, int sortOrder)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Component name cannot be empty.", nameof(name));
        if (maxMark <= 0)
            throw new ArgumentException("MaxMark must be positive.", nameof(maxMark));

        Name = name.Trim();
        MaxMark = maxMark;
        SortOrder = sortOrder;
    }
}
