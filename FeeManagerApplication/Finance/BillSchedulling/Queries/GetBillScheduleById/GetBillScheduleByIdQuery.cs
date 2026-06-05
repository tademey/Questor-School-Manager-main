using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using FeeManagerApplication.Finance.DTOs;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetBillScheduleById;

public record GetBillScheduleByIdQuery(Guid Id) : IRequest<BillScheduleDTO?>;
