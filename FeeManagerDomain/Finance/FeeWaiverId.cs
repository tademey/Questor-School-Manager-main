namespace FeeManagerDomain.Finance;

public readonly record struct FeeWaiverId
{
    public Guid Value { get; }

    public FeeWaiverId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("FeeWaiverId cannot be empty.", nameof(value));
        Value = value;
    }

    public static FeeWaiverId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(FeeWaiverId id) => id.Value;
    public override string ToString() => Value.ToString();
}
