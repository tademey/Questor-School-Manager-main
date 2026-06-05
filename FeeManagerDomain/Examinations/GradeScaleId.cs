namespace FeeManagerDomain.Examinations;

public readonly record struct GradeScaleId
{
    public Guid Value { get; }

    public GradeScaleId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("GradeScaleId cannot be empty.", nameof(value));
        Value = value;
    }

    public static GradeScaleId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(GradeScaleId id) => id.Value;
    public override string ToString() => Value.ToString();
}
