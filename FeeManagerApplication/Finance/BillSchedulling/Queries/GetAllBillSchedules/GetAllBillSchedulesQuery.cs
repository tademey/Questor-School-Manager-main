using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using FeeManagerApplication.Finance.DTOs;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetAllBillSchedules;

public record GetAllBillSchedulesQuery : IRequest<IReadOnlyList<BillScheduleDTO>>;
