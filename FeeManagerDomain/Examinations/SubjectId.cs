namespace FeeManagerDomain.Examinations;

public readonly record struct SubjectId
{
    public Guid Value { get; }

    public SubjectId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("SubjectId cannot be empty.", nameof(value));
        Value = value;
    }

    public static SubjectId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(SubjectId id) => id.Value;
    public override string ToString() => Value.ToString();
}
