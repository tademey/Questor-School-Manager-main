namespace FeeManagerDomain.Students;

public readonly record struct StudentId
{
    public Guid Value { get; }

    public StudentId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("StudentId cannot be empty.", nameof(value));
        Value = value;
    }

    public static StudentId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(StudentId id) => id.Value;
    public override string ToString() => Value.ToString();
}
