using FeeManagerApplication.Examinations.DTOs;
using FeeManagerApplication.Examinations.Queries.GetStudentTermReport;
using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Queries.GetClassTermReports;

public record GetClassTermReportsQuery(Guid GradeId, Guid TermId) : IRequest<IEnumerable<StudentTermReportDTO>>;

public class GetClassTermReportsQueryHandler : IRequestHandler<GetClassTermReportsQuery, IEnumerable<StudentTermReportDTO>>
{
    private readonly IStudentTermReportRepository _reportRepository;

    public GetClassTermReportsQueryHandler(IStudentTermReportRepository reportRepository)
        => _reportRepository = reportRepository;

    public async Task<IEnumerable<StudentTermReportDTO>> Handle(GetClassTermReportsQuery request, CancellationToken cancellationToken)
    {
        var reports = await _reportRepository.GetAllForGradeTermAsync(request.GradeId, request.TermId);
        return reports.Select(GetStudentTermReportQueryHandler.MapToDTO).OrderBy(r => r.OverallPosition);
    }
}
