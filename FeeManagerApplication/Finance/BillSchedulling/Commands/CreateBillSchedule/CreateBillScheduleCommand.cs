using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.CreateBillSchedule;

public record CreateBillScheduleCommand(
    Guid BillItemId,
    Guid GradeId,
    decimal Amount,
    Guid AcademicTermId,
    string? Description
) : IRequest<BillScheduleDTO>;
