namespace FeeManagerDomain.Finance;

public readonly record struct BalanceCarryForwardId
{
    public Guid Value { get; }

    public BalanceCarryForwardId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("BalanceCarryForwardId cannot be empty.", nameof(value));
        Value = value;
    }

    public static BalanceCarryForwardId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(BalanceCarryForwardId id) => id.Value;
    public override string ToString() => Value.ToString();
}
