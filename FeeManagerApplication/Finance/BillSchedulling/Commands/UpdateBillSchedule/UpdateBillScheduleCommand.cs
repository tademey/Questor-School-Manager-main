using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.UpdateBillSchedule;

public record UpdateBillScheduleCommand(
    Guid Id,
    Guid BillItemId,
    Guid GradeId,
    decimal Amount,
    Guid AcademicTermId,
    string? Description
) : IRequest<BillScheduleDTO>;
