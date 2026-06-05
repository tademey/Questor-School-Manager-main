namespace FeeManagerDomain.Finance;

public readonly record struct RefundId
{
    public Guid Value { get; }

    public RefundId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("RefundId cannot be empty.", nameof(value));
        Value = value;
    }

    public static RefundId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(RefundId id) => id.Value;
    public override string ToString() => Value.ToString();
}
