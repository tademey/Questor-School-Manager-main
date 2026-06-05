namespace FeeManagerDomain.StudentServices;

public readonly record struct ServiceSubscriptionId
{
    public Guid Value { get; }

    public ServiceSubscriptionId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("ServiceSubscriptionId cannot be empty.", nameof(value));
        Value = value;
    }

    public static ServiceSubscriptionId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(ServiceSubscriptionId id) => id.Value;
    public override string ToString() => Value.ToString();
}
