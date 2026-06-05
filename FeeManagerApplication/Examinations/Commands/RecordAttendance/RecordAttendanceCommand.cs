using FeeManagerDomain.Examinations;
using FeeManagerDomain.Examinations.Attendance;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.RecordAttendance;

public record AttendanceEntryInput(Guid StudentId, AttendanceStatus Status);

public record RecordAttendanceCommand(
    Guid GradeId,
    Guid TermId,
    DateTime SessionDate,
    Guid RecordedByStaffId,
    List<AttendanceEntryInput> Entries
) : IRequest<Guid>;
