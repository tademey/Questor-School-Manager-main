namespace FeeManagerDomain.Examinations.Attendance;

public readonly record struct AttendanceSessionId
{
    public Guid Value { get; }

    public AttendanceSessionId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("AttendanceSessionId cannot be empty.", nameof(value));
        Value = value;
    }

    public static AttendanceSessionId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(AttendanceSessionId id) => id.Value;
    public override string ToString() => Value.ToString();
}
