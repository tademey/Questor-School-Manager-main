using FeeManagerApplication.Examinations.DTOs;
using FeeManagerDomain.Examinations.Attendance;
using MediatR;

namespace FeeManagerApplication.Examinations.Queries.GetTermAttendanceSummary;

public record GetTermAttendanceSummaryQuery(Guid GradeId, Guid TermId) : IRequest<IEnumerable<StudentAttendanceSummaryDTO>>;

public class GetTermAttendanceSummaryQueryHandler : IRequestHandler<GetTermAttendanceSummaryQuery, IEnumerable<StudentAttendanceSummaryDTO>>
{
    private readonly IAttendanceSessionRepository _attendanceRepository;

    public GetTermAttendanceSummaryQueryHandler(IAttendanceSessionRepository attendanceRepository)
        => _attendanceRepository = attendanceRepository;

    public async Task<IEnumerable<StudentAttendanceSummaryDTO>> Handle(
        GetTermAttendanceSummaryQuery request, CancellationToken cancellationToken)
    {
        var summaries = await _attendanceRepository.GetTermAttendanceSummaryAsync(request.GradeId, request.TermId);
        return summaries.Select(s => new StudentAttendanceSummaryDTO
        {
            StudentId = s.studentId,
            DaysPresent = s.daysPresent,
            DaysAbsent = s.daysAbsent,
            DaysExcused = s.daysExcused,
            TotalSessions = s.totalSessions
        });
    }
}
