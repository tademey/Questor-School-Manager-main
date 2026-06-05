using FeeManagerDomain.Common;
using FeeManagerDomain.Common.Events;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Examinations;

/// <summary>
/// Subject aggregate root. Represents a subject in the school's catalogue for a given
/// level group (e.g., "Mathematics" for JHS). A subject can be core (assigned to all
/// classes in its level group) or an elective (assigned to specific classes via
/// GradeSubjectAssignment).
/// </summary>
public class Subject : IAggregateRoot
{
    // --- IAggregateRoot ---
    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    public void ClearDomainEvents() => _domainEvents.Clear();
    private void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    // --- Identity ---
    public SubjectId Id { get; private set; }
    public int TenantId { get; private set; }

    [Required, MaxLength(150)]
    public string Name { get; private set; } = string.Empty;

    /// <summary>Short code used on the report card (e.g. "MATH", "ENG").</summary>
    [Required, MaxLength(20)]
    public string Code { get; private set; } = string.Empty;

    /// <summary>Which level group this subject belongs to.</summary>
    public LevelGroup LevelGroup { get; private set; }

    /// <summary>
    /// Core subjects are automatically available to every class in the level group.
    /// Electives must be explicitly assigned to classes via GradeSubjectAssignment.
    /// </summary>
    public bool IsCore { get; private set; }

    /// <summary>Display order on score entry forms and report cards.</summary>
    public int SortOrder { get; private set; }

    public bool IsActive { get; private set; }
    public DateTime CreatedDate { get; private set; }
    public DateTime? LastModifiedDate { get; private set; }

    // --- Owned objects ---
    public SubjectExamConfig ExamConfig { get; private set; } = SubjectExamConfig.Default();

    private readonly List<ClassScoreComponentDef> _componentDefs = new();
    public IReadOnlyCollection<ClassScoreComponentDef> ComponentDefs => _componentDefs.AsReadOnly();

    // --- EF Core constructor ---
    private Subject() { }

    // --- Factory ---
    public static Subject Create(
        int tenantId,
        string name,
        string code,
        LevelGroup levelGroup,
        bool isCore,
        int sortOrder,
        decimal classScoreMaxMark = 30m,
        decimal examScoreMaxMark = 70m,
        bool hasComponents = false)
    {
        if (tenantId <= 0)
            throw new ArgumentException("TenantId must be positive.", nameof(tenantId));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Subject name cannot be empty.", nameof(name));
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Subject code cannot be empty.", nameof(code));

        var subject = new Subject
        {
            Id = SubjectId.New(),
            TenantId = tenantId,
            Name = name.Trim(),
            Code = code.Trim().ToUpperInvariant(),
            LevelGroup = levelGroup,
            IsCore = isCore,
            SortOrder = sortOrder,
            IsActive = true,
            CreatedDate = DateTime.UtcNow,
            ExamConfig = SubjectExamConfig.Create(classScoreMaxMark, examScoreMaxMark, hasComponents)
        };

        return subject;
    }

    // --- Domain Methods ---

    public void UpdateDetails(
        string name,
        string code,
        LevelGroup levelGroup,
        bool isCore,
        int sortOrder,
        decimal classScoreMaxMark,
        decimal examScoreMaxMark,
        bool hasComponents)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Subject name cannot be empty.", nameof(name));
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Subject code cannot be empty.", nameof(code));

        Name = name.Trim();
        Code = code.Trim().ToUpperInvariant();
        LevelGroup = levelGroup;
        IsCore = isCore;
        SortOrder = sortOrder;
        ExamConfig.Update(classScoreMaxMark, examScoreMaxMark, hasComponents);
        LastModifiedDate = DateTime.UtcNow;

        // If HasComponents is toggled off, clear existing component definitions
        if (!hasComponents)
            _componentDefs.Clear();
    }

    public ClassScoreComponentDef AddComponent(string name, decimal maxMark, int sortOrder)
    {
        if (!ExamConfig.HasComponents)
            throw new InvalidOperationException("Cannot add components to a subject that does not use component-based class scores.");

        var totalComponentMax = _componentDefs.Sum(c => c.MaxMark) + maxMark;
        if (totalComponentMax > ExamConfig.ClassScoreMaxMark)
            throw new InvalidOperationException(
                $"Total component max marks ({totalComponentMax}) would exceed the class score max mark ({ExamConfig.ClassScoreMaxMark}).");

        var component = ClassScoreComponentDef.Create(Id.Value, name, maxMark, sortOrder);
        _componentDefs.Add(component);
        LastModifiedDate = DateTime.UtcNow;
        return component;
    }

    public void RemoveComponent(Guid componentId)
    {
        var component = _componentDefs.FirstOrDefault(c => c.Id == componentId)
            ?? throw new InvalidOperationException($"Component {componentId} not found on subject {Id}.");
        _componentDefs.Remove(component);
        LastModifiedDate = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        LastModifiedDate = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        LastModifiedDate = DateTime.UtcNow;
    }
}
