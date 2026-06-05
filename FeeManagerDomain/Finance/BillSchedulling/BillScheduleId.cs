namespace FeeManagerDomain.Finance.BillSchedulling;

public readonly record struct BillScheduleId
{
    public Guid Value { get; }

    public BillScheduleId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("BillScheduleId cannot be empty.", nameof(value));
        Value = value;
    }

    public static BillScheduleId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(BillScheduleId id) => id.Value;
    public override string ToString() => Value.ToString();
}
