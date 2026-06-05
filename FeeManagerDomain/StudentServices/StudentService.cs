namespace FeeManagerDomain.StudentServices;

/// <summary>
/// Represents a service offered by the school (catalogue entry).
/// This is a reference entity — not an aggregate root.
/// Billing rules are child entities owned by this service.
/// </summary>
public class StudentService
{
    private readonly List<ServiceBillingRule> _billingRules = new();

    private StudentService() { }

    public StudentServiceId Id { get; private set; }
    public int TenantId { get; private set; }
    public ServiceCategory Category { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal BasePrice { get; private set; }
    public BillingFrequency BillingFrequency { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedDate { get; private set; }
    public DateTime? LastModifiedDate { get; private set; }

    public IReadOnlyCollection<ServiceBillingRule> BillingRules => _billingRules.AsReadOnly();

    public static StudentService Create(
        int tenantId,
        ServiceCategory category,
        string name,
        decimal basePrice,
        BillingFrequency billingFrequency,
        string? description = null)
    {
        if (tenantId <= 0) throw new ArgumentException("TenantId must be positive.", nameof(tenantId));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Service name is required.", nameof(name));
        if (basePrice < 0) throw new ArgumentException("Base price cannot be negative.", nameof(basePrice));

        return new StudentService
        {
            Id = StudentServiceId.New(),
            TenantId = tenantId,
            Category = category,
            Name = name.Trim(),
            Description = description?.Trim(),
            BasePrice = basePrice,
            BillingFrequency = billingFrequency,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };
    }

    public void UpdateDetails(string name, decimal basePrice, BillingFrequency billingFrequency, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Service name is required.", nameof(name));
        if (basePrice < 0) throw new ArgumentException("Base price cannot be negative.", nameof(basePrice));

        Name = name.Trim();
        BasePrice = basePrice;
        BillingFrequency = billingFrequency;
        Description = description?.Trim();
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

    public void AddBillingRule(ServiceBillingRule rule)
    {
        if (rule == null) throw new ArgumentNullException(nameof(rule));
        _billingRules.Add(rule);
        LastModifiedDate = DateTime.UtcNow;
    }

    public void UpdateBillingRule(
        Guid ruleId,
        string ruleName,
        decimal? fixedPrice,
        decimal? discountPercentage,
        decimal? discountAmount,
        string? conditionKey,
        string? description,
        int priority,
        bool isActive)
    {
        var rule = _billingRules.FirstOrDefault(r => r.Id.Value == ruleId)
            ?? throw new InvalidOperationException($"Billing rule {ruleId} not found on service '{Name}'.");
        rule.UpdateDetails(ruleName, fixedPrice, discountPercentage, discountAmount, conditionKey, description, priority, isActive);
        LastModifiedDate = DateTime.UtcNow;
    }

    public void RemoveBillingRule(Guid ruleId)
    {
        var rule = _billingRules.FirstOrDefault(r => r.Id.Value == ruleId)
            ?? throw new InvalidOperationException($"Billing rule {ruleId} not found on service '{Name}'.");
        _billingRules.Remove(rule);
        LastModifiedDate = DateTime.UtcNow;
    }
}
