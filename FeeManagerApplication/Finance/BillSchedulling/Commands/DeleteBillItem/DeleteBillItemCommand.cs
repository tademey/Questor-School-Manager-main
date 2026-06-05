using MediatR;

namespace FeeManagerApplication.Finance.Commands.DeleteBillItem;

public record DeleteBillItemCommand(Guid Id) : IRequest;
