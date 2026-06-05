namespace FeeManagerDomain.Finance;

public readonly record struct StudentAccountId
{
    public Guid Value { get; }

    public StudentAccountId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("StudentAccountId cannot be empty.", nameof(value));
        Value = value;
    }

    public static StudentAccountId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(StudentAccountId id) => id.Value;
    public override string ToString() => Value.ToString();
}
