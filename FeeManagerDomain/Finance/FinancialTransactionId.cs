namespace FeeManagerDomain.Finance;

public readonly record struct FinancialTransactionId
{
    public Guid Value { get; }

    public FinancialTransactionId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("FinancialTransactionId cannot be empty.", nameof(value));
        Value = value;
    }

    public static FinancialTransactionId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(FinancialTransactionId id) => id.Value;
    public override string ToString() => Value.ToString();
}
