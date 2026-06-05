using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using FeeManagerApplication.Finance.DTOs;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetAllBillItems;

public record GetAllBillItemsQuery : IRequest<List<BillItemDTO>>;
