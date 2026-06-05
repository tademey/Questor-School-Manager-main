using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.CreateBillItem;

public record CreateBillItemCommand(
    string BillCode,
    string BillName,
    string? BillDescription,
    int AllocationPriority = 0
) : IRequest<BillItemDTO>;
