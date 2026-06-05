using FeeManagerApplication.Examinations.DTOs;
using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Queries.GetStudentTermReport;

public record GetStudentTermReportQuery(Guid StudentId, Guid TermId) : IRequest<StudentTermReportDTO?>;

public class GetStudentTermReportQueryHandler : IRequestHandler<GetStudentTermReportQuery, StudentTermReportDTO?>
{
    private readonly IStudentTermReportRepository _reportRepository;

    public GetStudentTermReportQueryHandler(IStudentTermReportRepository reportRepository)
        => _reportRepository = reportRepository;

    public async Task<StudentTermReportDTO?> Handle(GetStudentTermReportQuery request, CancellationToken cancellationToken)
    {
        var report = await _reportRepository.GetForStudentTermAsync(request.StudentId, request.TermId);
        return report is null ? null : MapToDTO(report);
    }

    internal static StudentTermReportDTO MapToDTO(StudentTermReport r) => new()
    {
        Id = r.Id.Value,
        StudentId = r.StudentId,
        TermId = r.TermId,
        GradeId = r.GradeId,
        StudentName = r.StudentName,
        StudentNumber = r.StudentNumber,
        GradeName = r.GradeName,
        TermName = r.TermName,
        AcademicYearName = r.AcademicYearName,
        TotalAggregate = r.TotalAggregate,
        AverageScore = r.AverageScore,
        OverallPosition = r.OverallPosition,
        ClassSize = r.ClassSize,
        AttendanceDaysPresent = r.AttendanceDaysPresent,
        AttendanceDaysTotal = r.AttendanceDaysTotal,
        ConductRemark = r.ConductRemark,
        TeacherRemark = r.TeacherRemark,
        HeadTeacherRemark = r.HeadTeacherRemark,
        PromotionStatus = r.PromotionStatus.HasValue ? (int)r.PromotionStatus.Value : null,
        PromotionStatusName = r.PromotionStatus?.ToString(),
        NextTermResumptionDate = r.NextTermResumptionDate,
        IsGenerated = r.IsGenerated,
        IsFinalized = r.IsFinalized,
        GeneratedDate = r.GeneratedDate,
        SubjectLines = r.SubjectLines.OrderBy(l => l.SortOrder).Select(l => new SubjectReportLineDTO
        {
            SubjectId = l.SubjectId,
            SubjectName = l.SubjectName,
            SubjectCode = l.SubjectCode,
            SortOrder = l.SortOrder,
            ClassScore = l.ClassScore,
            ExamScore = l.ExamScore,
            Total = l.Total,
            GradeLetter = l.GradeLetter,
            GradeRemarks = l.GradeRemarks,
            SubjectPosition = l.SubjectPosition
        }).ToList()
    };
}
