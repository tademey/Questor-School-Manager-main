using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Examinations;

/// <summary>
/// A single score band in a GradeScale.
/// Example: LowerBound=80, UpperBound=100, GradeLetter="A", Remarks="Excellent".
/// Bounds are inclusive on the lower end and inclusive on the upper end.
/// </summary>
public class GradeScaleBand
{
    public Guid Id { get; private set; }

    /// <summary>FK back to the owning GradeScale.</summary>
    public GradeScaleId GradeScaleId { get; private set; }

    /// <summary>Minimum score (inclusive) to achieve this grade. On a 0–100 scale.</summary>
    public decimal LowerBound { get; private set; }

    /// <summary>Maximum score (inclusive) for this grade. On a 0–100 scale.</summary>
    public decimal UpperBound { get; private set; }

    /// <summary>Grade letter shown on report (e.g. "A", "B2", "1").</summary>
    [Required, MaxLength(10)]
    public string GradeLetter { get; private set; } = string.Empty;

    /// <summary>Descriptive remark printed on the report (e.g. "Excellent", "Very Good").</summary>
    [MaxLength(100)]
    public string? Remarks { get; private set; }

    /// <summary>Sort order for display — bands should be listed highest to lowest.</summary>
    public int SortOrder { get; private set; }

    // EF Core constructor
    private GradeScaleBand() { }

    public static GradeScaleBand Create(
        Guid gradeScaleId,
        decimal lowerBound,
        decimal upperBound,
        string gradeLetter,
        string? remarks,
        int sortOrder)
    {
        if (lowerBound < 0 || lowerBound > 100)
            throw new ArgumentOutOfRangeException(nameof(lowerBound), "Lower bound must be between 0 and 100.");
        if (upperBound < lowerBound || upperBound > 100)
            throw new ArgumentOutOfRangeException(nameof(upperBound), "Upper bound must be >= lower bound and <= 100.");
        if (string.IsNullOrWhiteSpace(gradeLetter))
            throw new ArgumentException("Grade letter cannot be empty.", nameof(gradeLetter));

        return new GradeScaleBand
        {
            Id = Guid.CreateVersion7(),
            GradeScaleId = new GradeScaleId(gradeScaleId),
            LowerBound = lowerBound,
            UpperBound = upperBound,
            GradeLetter = gradeLetter.Trim(),
            Remarks = remarks?.Trim(),
            SortOrder = sortOrder
        };
    }

    public bool Contains(decimal score) => score >= LowerBound && score <= UpperBound;
}
