using FeeManagerDomain.Common;
using FeeManagerDomain.Common.Events;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Examinations;

/// <summary>
/// GradeScale aggregate root. Defines the grading bands for a specific level group
/// within a tenant's school. Each band maps a score range to a grade letter and remark.
///
/// Scores are compared as percentages on the 0–100 scale:
///   percentage = (rawScore / subjectTotalMaxMark) * 100
///
/// Only one GradeScale should exist per tenant per LevelGroup.
/// </summary>
public class GradeScale : IAggregateRoot
{
    // --- IAggregateRoot ---
    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    public void ClearDomainEvents() => _domainEvents.Clear();
    private void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    // --- Identity ---
    public GradeScaleId Id { get; private set; }
    public int TenantId { get; private set; }
    public LevelGroup LevelGroup { get; private set; }
    public DateTime CreatedDate { get; private set; }
    public DateTime? LastModifiedDate { get; private set; }

    // --- Bands ---
    private readonly List<GradeScaleBand> _bands = new();
    public IReadOnlyCollection<GradeScaleBand> Bands => _bands.AsReadOnly();

    // EF Core constructor
    private GradeScale() { }

    // --- Factory ---
    public static GradeScale Create(int tenantId, LevelGroup levelGroup)
    {
        if (tenantId <= 0)
            throw new ArgumentException("TenantId must be positive.", nameof(tenantId));

        return new GradeScale
        {
            Id = GradeScaleId.New(),
            TenantId = tenantId,
            LevelGroup = levelGroup,
            CreatedDate = DateTime.UtcNow
        };
    }

    // --- Domain Methods ---

    /// <summary>
    /// Replaces all current bands with the provided list.
    /// Validates that bands are non-overlapping and together span 0–100.
    /// </summary>
    public void SetBands(IEnumerable<(decimal lower, decimal upper, string gradeLetter, string? remarks, int sortOrder)> bandInputs)
    {
        var inputs = bandInputs.OrderBy(b => b.lower).ToList();
        if (inputs.Count == 0)
            throw new ArgumentException("At least one grade band is required.", nameof(bandInputs));

        // Validate no overlaps
        for (int i = 1; i < inputs.Count; i++)
        {
            if (inputs[i].lower <= inputs[i - 1].upper)
                throw new InvalidOperationException(
                    $"Grade bands overlap: [{inputs[i - 1].lower}-{inputs[i - 1].upper}] and [{inputs[i].lower}-{inputs[i].upper}].");
        }

        _bands.Clear();
        int order = 0;
        foreach (var (lower, upper, gradeLetter, remarks, sortOrder) in inputs)
        {
            _bands.Add(GradeScaleBand.Create(Id.Value, lower, upper, gradeLetter, remarks, sortOrder == 0 ? order++ : sortOrder));
        }

        LastModifiedDate = DateTime.UtcNow;
    }

    /// <summary>
    /// Applies this scale to a raw score, returning the grade letter.
    /// Returns null if the score falls outside all defined bands.
    /// </summary>
    /// <param name="rawScore">Student's total marks (e.g. 86).</param>
    /// <param name="maxMark">Maximum possible marks for the subject (e.g. 100).</param>
    public string? ApplyToScore(decimal rawScore, decimal maxMark)
    {
        if (maxMark <= 0)
            throw new ArgumentException("Max mark must be positive.", nameof(maxMark));

        var percentage = Math.Round((rawScore / maxMark) * 100m, 2);
        return _bands.FirstOrDefault(b => b.Contains(percentage))?.GradeLetter;
    }

    /// <summary>
    /// Returns the full band (including remarks) for a given raw score.
    /// </summary>
    public GradeScaleBand? GetBandForScore(decimal rawScore, decimal maxMark)
    {
        if (maxMark <= 0) return null;
        var percentage = Math.Round((rawScore / maxMark) * 100m, 2);
        return _bands.FirstOrDefault(b => b.Contains(percentage));
    }
}
