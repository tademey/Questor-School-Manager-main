using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using FeeManagerApplication.Finance.DTOs;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetBillItemById;

public record GetBillItemByIdQuery(Guid Id) : IRequest<BillItemDTO?>;
