namespace FeeManagerDomain.StudentServices;

/// <summary>
/// A pricing rule attached to a StudentService.
/// Child entity — owned by and only accessible through StudentService.
/// </summary>
public class ServiceBillingRule
{
    private ServiceBillingRule() { }

    public ServiceBillingRuleId Id { get; private set; }
    public int TenantId { get; private set; }
    public StudentServiceId StudentServiceId { get; private set; }
    public BillingRuleType RuleType { get; private set; }
    public string RuleName { get; private set; } = string.Empty;
    public string? RuleDescription { get; private set; }

    /// <summary>Fixed price override for this rule. If set, replaces base price entirely.</summary>
    public decimal? FixedPrice { get; private set; }

    /// <summary>Percentage discount to apply to base price (0-100).</summary>
    public decimal? DiscountPercentage { get; private set; }

    /// <summary>Fixed monetary discount to subtract from base price.</summary>
    public decimal? DiscountAmount { get; private set; }

    /// <summary>
    /// Optional key matching a subscription's ConditionKey (e.g. "Adenta", "FullBoard").
    /// Null means this rule applies universally to all subscriptions of this service.
    /// </summary>
    public string? ConditionKey { get; private set; }

    /// <summary>Lower value = higher priority when multiple rules match.</summary>
    public int Priority { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedDate { get; private set; }

    public static ServiceBillingRule CreateFixedPriceRule(
        int tenantId,
        StudentServiceId studentServiceId,
        BillingRuleType ruleType,
        string ruleName,
        decimal fixedPrice,
        string? conditionKey = null,
        string? description = null,
        int priority = 100)
    {
        if (fixedPrice < 0) throw new ArgumentException("Fixed price cannot be negative.", nameof(fixedPrice));

        return new ServiceBillingRule
        {
            Id = ServiceBillingRuleId.New(),
            TenantId = tenantId,
            StudentServiceId = studentServiceId,
            RuleType = ruleType,
            RuleName = ruleName.Trim(),
            RuleDescription = description?.Trim(),
            FixedPrice = fixedPrice,
            ConditionKey = conditionKey,
            Priority = priority,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };
    }

    public static ServiceBillingRule CreateDiscountRule(
        int tenantId,
        StudentServiceId studentServiceId,
        BillingRuleType ruleType,
        string ruleName,
        decimal? discountPercentage = null,
        decimal? discountAmount = null,
        string? conditionKey = null,
        string? description = null,
        int priority = 100)
    {
        if (discountPercentage == null && discountAmount == null)
            throw new ArgumentException("Either discountPercentage or discountAmount must be provided.");
        if (discountPercentage is < 0 or > 100)
            throw new ArgumentException("Discount percentage must be between 0 and 100.", nameof(discountPercentage));
        if (discountAmount < 0)
            throw new ArgumentException("Discount amount cannot be negative.", nameof(discountAmount));

        return new ServiceBillingRule
        {
            Id = ServiceBillingRuleId.New(),
            TenantId = tenantId,
            StudentServiceId = studentServiceId,
            RuleType = ruleType,
            RuleName = ruleName.Trim(),
            RuleDescription = description?.Trim(),
            DiscountPercentage = discountPercentage,
            DiscountAmount = discountAmount,
            ConditionKey = conditionKey,
            Priority = priority,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Calculates the effective price for this rule given the service's base price.
    /// </summary>
    public decimal CalculatePrice(decimal basePrice)
    {
        if (FixedPrice.HasValue)
            return FixedPrice.Value;

        if (DiscountPercentage.HasValue)
            return basePrice * (1 - DiscountPercentage.Value / 100m);

        if (DiscountAmount.HasValue)
            return Math.Max(0, basePrice - DiscountAmount.Value);

        return basePrice;
    }

    /// <summary>
    /// Returns true if this rule applies to the given condition key.
    /// A null ConditionKey on the rule means it applies universally.
    /// </summary>
    public bool AppliesTo(string? conditionKey)
    {
        if (ConditionKey == null) return true;
        return string.Equals(ConditionKey, conditionKey, StringComparison.OrdinalIgnoreCase);
    }

    public void UpdatePriority(int priority)
    {
        Priority = priority;
    }

    public void UpdateDetails(
        string ruleName,
        decimal? fixedPrice,
        decimal? discountPercentage,
        decimal? discountAmount,
        string? conditionKey,
        string? description,
        int priority,
        bool isActive)
    {
        if (string.IsNullOrWhiteSpace(ruleName)) throw new ArgumentException("Rule name is required.", nameof(ruleName));
        if (fixedPrice == null && discountPercentage == null && discountAmount == null)
            throw new ArgumentException("At least one pricing value (fixedPrice, discountPercentage, or discountAmount) must be provided.");
        if (discountPercentage is < 0 or > 100)
            throw new ArgumentException("Discount percentage must be between 0 and 100.", nameof(discountPercentage));
        if (discountAmount < 0)
            throw new ArgumentException("Discount amount cannot be negative.", nameof(discountAmount));

        RuleName = ruleName.Trim();
        FixedPrice = fixedPrice;
        DiscountPercentage = discountPercentage;
        DiscountAmount = discountAmount;
        ConditionKey = conditionKey;
        RuleDescription = description?.Trim();
        Priority = priority;
        IsActive = isActive;
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}
