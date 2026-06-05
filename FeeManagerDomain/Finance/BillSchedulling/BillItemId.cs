namespace FeeManagerDomain.Finance.BillSchedulling;

public readonly record struct BillItemId
{
    public Guid Value { get; }

    public BillItemId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("BillItemId cannot be empty.", nameof(value));
        Value = value;
    }

    public static BillItemId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(BillItemId id) => id.Value;
    public override string ToString() => Value.ToString();
}
