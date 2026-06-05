namespace FeeManagerDomain.Examinations;

public readonly record struct StudentTermReportId
{
    public Guid Value { get; }

    public StudentTermReportId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("StudentTermReportId cannot be empty.", nameof(value));
        Value = value;
    }

    public static StudentTermReportId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(StudentTermReportId id) => id.Value;
    public override string ToString() => Value.ToString();
}
