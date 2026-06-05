using MediatR;

namespace FeeManagerApplication.Finance.Commands.UpdateBill
{
    public record UpdateBillCommand(string StudentNumber, Guid BillId, string Description, decimal Amount) : IRequest<bool>;
}
