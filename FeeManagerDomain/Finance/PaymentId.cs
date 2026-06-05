namespace FeeManagerDomain.Finance;

public readonly record struct PaymentId
{
    public Guid Value { get; }

    public PaymentId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("PaymentId cannot be empty.", nameof(value));
        Value = value;
    }

    public static PaymentId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(PaymentId id) => id.Value;
    public override string ToString() => Value.ToString();
}
