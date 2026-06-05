namespace FeeManagerDomain.Grades;

public readonly record struct LevelId
{
    public Guid Value { get; }

    public LevelId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("LevelId cannot be empty.", nameof(value));
        Value = value;
    }

    public static LevelId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(LevelId id) => id.Value;
    public override string ToString() => Value.ToString();
}
