namespace FeeManagerDomain.Finance;

public readonly record struct BillPaymentLineId
{
    public Guid Value { get; }

    public BillPaymentLineId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("BillPaymentLineId cannot be empty.", nameof(value));
        Value = value;
    }

    public static BillPaymentLineId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(BillPaymentLineId id) => id.Value;
    public override string ToString() => Value.ToString();
}
