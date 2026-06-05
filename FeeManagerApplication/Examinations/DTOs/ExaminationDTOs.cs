namespace FeeManagerApplication.Examinations.DTOs;

// --- Subject ---

public class SubjectDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int LevelGroup { get; set; }
    public string LevelGroupName { get; set; } = string.Empty;
    public bool IsCore { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public decimal ClassScoreMaxMark { get; set; }
    public decimal ExamScoreMaxMark { get; set; }
    public bool HasComponents { get; set; }
    public List<ComponentDefDTO> ComponentDefs { get; set; } = new();
}

public class ComponentDefDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal MaxMark { get; set; }
    public int SortOrder { get; set; }
}

// --- Grade Scale ---

public class GradeScaleDTO
{
    public Guid Id { get; set; }
    public int LevelGroup { get; set; }
    public string LevelGroupName { get; set; } = string.Empty;
    public List<GradeScaleBandDTO> Bands { get; set; } = new();
}

public class GradeScaleBandDTO
{
    public Guid Id { get; set; }
    public decimal LowerBound { get; set; }
    public decimal UpperBound { get; set; }
    public string GradeLetter { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public int SortOrder { get; set; }
}

// --- Score Sheet ---

public class ScoreSheetSummaryDTO
{
    public Guid Id { get; set; }
    public Guid TermId { get; set; }
    public Guid GradeId { get; set; }
    public string GradeName { get; set; } = string.Empty;
    public Guid SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public string SubjectCode { get; set; } = string.Empty;
    public int Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public int TotalStudents { get; set; }
    public int CompletedStudents { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? SubmittedDate { get; set; }
    public DateTime? LockedDate { get; set; }
}

public class ScoreSheetDetailDTO : ScoreSheetSummaryDTO
{
    public bool HasComponents { get; set; }
    public decimal ClassScoreMaxMark { get; set; }
    public decimal ExamScoreMaxMark { get; set; }
    public List<ComponentDefDTO> ComponentDefs { get; set; } = new();
    public List<StudentScoreDTO> Scores { get; set; } = new();
}

public class StudentScoreDTO
{
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string StudentNumber { get; set; } = string.Empty;
    public decimal? ClassScore { get; set; }
    public decimal? ExamScore { get; set; }
    public decimal? Total { get; set; }
    public string? GradeLetter { get; set; }
    public int? SubjectPosition { get; set; }
    public List<ComponentEntryDTO> ComponentEntries { get; set; } = new();
}

public class ComponentEntryDTO
{
    public Guid ComponentDefinitionId { get; set; }
    public string ComponentName { get; set; } = string.Empty;
    public decimal RawScore { get; set; }
}

// --- Student Term Report ---

public class StudentTermReportDTO
{
    public Guid Id { get; set; }
    public Guid StudentId { get; set; }
    public Guid TermId { get; set; }
    public Guid GradeId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string StudentNumber { get; set; } = string.Empty;
    public string GradeName { get; set; } = string.Empty;
    public string TermName { get; set; } = string.Empty;
    public string AcademicYearName { get; set; } = string.Empty;
    public decimal TotalAggregate { get; set; }
    public decimal? AverageScore { get; set; }
    public int? OverallPosition { get; set; }
    public int ClassSize { get; set; }
    public int AttendanceDaysPresent { get; set; }
    public int AttendanceDaysTotal { get; set; }
    public string? ConductRemark { get; set; }
    public string? TeacherRemark { get; set; }
    public string? HeadTeacherRemark { get; set; }
    public int? PromotionStatus { get; set; }
    public string? PromotionStatusName { get; set; }
    public DateTime? NextTermResumptionDate { get; set; }
    public bool IsGenerated { get; set; }
    public bool IsFinalized { get; set; }
    public DateTime? GeneratedDate { get; set; }
    public List<SubjectReportLineDTO> SubjectLines { get; set; } = new();
}

public class SubjectReportLineDTO
{
    public Guid SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public string SubjectCode { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public decimal? ClassScore { get; set; }
    public decimal? ExamScore { get; set; }
    public decimal? Total { get; set; }
    public string? GradeLetter { get; set; }
    public string? GradeRemarks { get; set; }
    public int? SubjectPosition { get; set; }
}

// --- Attendance ---

public class AttendanceSessionDTO
{
    public Guid Id { get; set; }
    public Guid GradeId { get; set; }
    public string GradeName { get; set; } = string.Empty;
    public Guid TermId { get; set; }
    public DateTime SessionDate { get; set; }
    public Guid RecordedByStaffId { get; set; }
    public int PresentCount { get; set; }
    public int AbsentCount { get; set; }
    public int ExcusedCount { get; set; }
    public List<AttendanceEntryDTO> Entries { get; set; } = new();
}

public class AttendanceEntryDTO
{
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
}

public class StudentAttendanceSummaryDTO
{
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int DaysPresent { get; set; }
    public int DaysAbsent { get; set; }
    public int DaysExcused { get; set; }
    public int TotalSessions { get; set; }
    public decimal AttendancePercentage => TotalSessions > 0
        ? Math.Round((decimal)DaysPresent / TotalSessions * 100, 1)
        : 0;
}

// --- Subject/Teacher assignments ---

public class GradeSubjectAssignmentDTO
{
    public Guid Id { get; set; }
    public Guid GradeId { get; set; }
    public string GradeName { get; set; } = string.Empty;
    public Guid SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public string SubjectCode { get; set; } = string.Empty;
    public DateTime AssignedDate { get; set; }
}

public class SubjectTeacherAssignmentDTO
{
    public Guid Id { get; set; }
    public Guid StaffId { get; set; }
    public string StaffName { get; set; } = string.Empty;
    public Guid GradeId { get; set; }
    public string GradeName { get; set; } = string.Empty;
    public Guid SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public Guid TermId { get; set; }
    public bool IsActive { get; set; }
}
