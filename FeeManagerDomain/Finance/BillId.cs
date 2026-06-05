namespace FeeManagerDomain.Finance;

public readonly record struct BillId
{
    public Guid Value { get; }

    public BillId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("BillId cannot be empty.", nameof(value));
        Value = value;
    }

    public static BillId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(BillId id) => id.Value;
    public override string ToString() => Value.ToString();
}
