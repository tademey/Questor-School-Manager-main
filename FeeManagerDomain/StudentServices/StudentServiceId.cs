namespace FeeManagerDomain.StudentServices;

public readonly record struct StudentServiceId
{
    public Guid Value { get; }

    public StudentServiceId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("StudentServiceId cannot be empty.", nameof(value));
        Value = value;
    }

    public static StudentServiceId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(StudentServiceId id) => id.Value;
    public override string ToString() => Value.ToString();
}
