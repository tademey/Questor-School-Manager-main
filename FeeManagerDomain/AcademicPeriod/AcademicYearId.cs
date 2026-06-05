namespace FeeManagerDomain.AcademicPeriod;

public readonly record struct AcademicYearId
{
    public Guid Value { get; }

    public AcademicYearId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("AcademicYearId cannot be empty.", nameof(value));
        Value = value;
    }

    public static AcademicYearId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(AcademicYearId id) => id.Value;
    public override string ToString() => Value.ToString();
}
