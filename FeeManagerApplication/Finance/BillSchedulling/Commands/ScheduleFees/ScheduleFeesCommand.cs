using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.ScheduleFees;

/// <summary>
/// Schedules fees for the current academic term across multiple grades and bill items.
/// Skips combinations that already exist (idempotent bulk operation).
/// </summary>
public record ScheduleFeesCommand(
    List<BillScheduleMiniDTO> BillSchedules,
    List<Guid> GradeIds
) : IRequest;
