using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using FeeManagerApplication.Finance.DTOs;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.UpdateBillItem;

public record UpdateBillItemCommand(
    Guid Id,
    string BillCode,
    string BillName,
    string? BillDescription,
    int AllocationPriority = 0
) : IRequest<BillItemDTO>;
