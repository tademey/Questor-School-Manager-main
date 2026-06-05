namespace FeeManagerDomain.AcademicPeriod;

public readonly record struct AcademicTermId
{
    public Guid Value { get; }

    public AcademicTermId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("AcademicTermId cannot be empty.", nameof(value));
        Value = value;
    }

    public static AcademicTermId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(AcademicTermId id) => id.Value;
    public override string ToString() => Value.ToString();
}
