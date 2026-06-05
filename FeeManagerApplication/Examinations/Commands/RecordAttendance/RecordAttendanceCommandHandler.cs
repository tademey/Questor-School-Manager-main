using FeeManagerDomain.Common;
using FeeManagerDomain.Examinations.Attendance;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.RecordAttendance;

public class RecordAttendanceCommandHandler : IRequestHandler<RecordAttendanceCommand, Guid>
{
    private readonly IAttendanceSessionRepository _attendanceRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITenantContext _tenantContext;

    public RecordAttendanceCommandHandler(
        IAttendanceSessionRepository attendanceRepository,
        IUnitOfWork unitOfWork,
        ITenantContext tenantContext)
    {
        _attendanceRepository = attendanceRepository;
        _unitOfWork = unitOfWork;
        _tenantContext = tenantContext;
    }

    public async Task<Guid> Handle(RecordAttendanceCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.CurrentTenantId
            ?? throw new InvalidOperationException("No tenant context.");

        var staffId = request.RecordedByStaffId;

        var dateUtc = DateTime.SpecifyKind(request.SessionDate.Date, DateTimeKind.Utc);

        var session = await _attendanceRepository.GetByGradeAndDateAsync(request.GradeId, dateUtc);
        if (session is null)
        {
            session = AttendanceSession.Create(tenantId, request.GradeId, request.TermId, dateUtc, staffId);
            await _attendanceRepository.AddAsync(session);
        }

        var entries = request.Entries.Select(e => (e.StudentId, e.Status));
        session.RecordAttendance(entries);

        await _attendanceRepository.UpdateAsync(session);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return session.Id.Value;
    }
}
