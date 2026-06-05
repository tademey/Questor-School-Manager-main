namespace FeeManagerDomain.Examinations;

/// <summary>
/// Groups the school levels for grading scale and report template selection.
/// Preschool and Primary share a template; JHS and SHS each have their own.
/// Maps from Level.LevelNumber: 1,2 → PreschoolAndPrimary; 3 → JHS; 4 → SHS.
/// </summary>
public enum LevelGroup
{
    PreschoolAndPrimary = 1,
    JHS = 2,
    SHS = 3
}

/// <summary>
/// Lifecycle state of a TermScoreSheet.
/// Draft → scores being entered; Submitted → teacher finalised entry;
/// Locked → admin locked, positions can be computed and reports generated.
/// </summary>
public enum ScoreSheetStatus
{
    Draft = 1,
    Submitted = 2,
    Locked = 3
}

/// <summary>
/// End-of-year promotion decision set by an admin/manager on each student's report.
/// </summary>
public enum PromotionStatus
{
    Promoted = 1,
    Retained = 2
}

/// <summary>
/// Daily attendance state for a student on a given session date.
/// </summary>
public enum AttendanceStatus
{
    Present = 1,
    Absent = 2,
    Excused = 3
}
