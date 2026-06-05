namespace FeeManagerDomain.Staff;

public readonly record struct StaffId
{
    public Guid Value { get; }

    public StaffId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("StaffId cannot be empty.", nameof(value));
        Value = value;
    }

    public static StaffId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(StaffId id) => id.Value;
    public override string ToString() => Value.ToString();
}
