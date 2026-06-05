using System.ComponentModel.DataAnnotations;

namespace FeeManagerWeb.Models.Examinations;

public class CreateSubjectViewModel
{
    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    /// <summary>1=Preschool/Primary, 2=JHS, 3=SHS</summary>
    [Required]
    public int LevelGroup { get; set; } = 2;

    public bool IsCore { get; set; }
    public int SortOrder { get; set; }
    public decimal ClassScoreMaxMark { get; set; } = 30m;
    public decimal ExamScoreMaxMark { get; set; } = 70m;
    public bool HasComponents { get; set; }
}

public class SetRemarksViewModel
{
    public Guid StudentId { get; set; }
    public Guid TermId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string? ConductRemark { get; set; }
    public string? TeacherRemark { get; set; }
    public string? HeadTeacherRemark { get; set; }
    /// <summary>1 = Promoted, 2 = Retained</summary>
    public int? PromotionStatus { get; set; }
    public DateTime? NextTermResumptionDate { get; set; }
}
