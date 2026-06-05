namespace FeeManagerDomain.StudentServices;

public readonly record struct ServiceBillingRuleId
{
    public Guid Value { get; }

    public ServiceBillingRuleId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("ServiceBillingRuleId cannot be empty.", nameof(value));
        Value = value;
    }

    public static ServiceBillingRuleId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(ServiceBillingRuleId id) => id.Value;
    public override string ToString() => Value.ToString();
}
