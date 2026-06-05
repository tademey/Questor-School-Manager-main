using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Examinations;

/// <summary>
/// Defines the scoring configuration for a subject — the maximum marks for class
/// and exam components, and whether the class score is broken into sub-components.
/// Owned by Subject (stored in the same row).
/// </summary>
public class SubjectExamConfig
{
    /// <summary>Maximum marks for the class/continuous assessment component (e.g. 30).</summary>
    public decimal ClassScoreMaxMark { get; private set; } = 30m;

    /// <summary>Maximum marks for the main exam component (e.g. 70).</summary>
    public decimal ExamScoreMaxMark { get; private set; } = 70m;

    /// <summary>
    /// Total possible marks (ClassScoreMaxMark + ExamScoreMaxMark).
    /// Used as denominator when computing grade from the GradeScale.
    /// </summary>
    public decimal TotalMaxMark => ClassScoreMaxMark + ExamScoreMaxMark;

    /// <summary>
    /// When true, teachers enter individual component scores (e.g., Test 1, Test 2, Test 3)
    /// that are summed to produce the class score instead of entering a single value.
    /// </summary>
    public bool HasComponents { get; private set; }

    // EF Core constructor
    private SubjectExamConfig() { }

    public static SubjectExamConfig Default() =>
        new() { ClassScoreMaxMark = 30m, ExamScoreMaxMark = 70m, HasComponents = false };

    public static SubjectExamConfig Create(decimal classScoreMaxMark, decimal examScoreMaxMark, bool hasComponents)
    {
        if (classScoreMaxMark <= 0)
            throw new ArgumentException("Class score max mark must be positive.", nameof(classScoreMaxMark));
        if (examScoreMaxMark <= 0)
            throw new ArgumentException("Exam score max mark must be positive.", nameof(examScoreMaxMark));

        return new SubjectExamConfig
        {
            ClassScoreMaxMark = classScoreMaxMark,
            ExamScoreMaxMark = examScoreMaxMark,
            HasComponents = hasComponents
        };
    }

    internal void Update(decimal classScoreMaxMark, decimal examScoreMaxMark, bool hasComponents)
    {
        if (classScoreMaxMark <= 0)
            throw new ArgumentException("Class score max mark must be positive.", nameof(classScoreMaxMark));
        if (examScoreMaxMark <= 0)
            throw new ArgumentException("Exam score max mark must be positive.", nameof(examScoreMaxMark));

        ClassScoreMaxMark = classScoreMaxMark;
        ExamScoreMaxMark = examScoreMaxMark;
        HasComponents = hasComponents;
    }
}
