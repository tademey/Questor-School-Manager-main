namespace FeeManagerDomain.Grades;

public readonly record struct GradeId
{
    public Guid Value { get; }

    public GradeId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("GradeId cannot be empty.", nameof(value));
        Value = value;
    }

    public static GradeId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(GradeId id) => id.Value;
    public override string ToString() => Value.ToString();
}
