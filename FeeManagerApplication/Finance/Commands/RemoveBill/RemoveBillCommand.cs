using MediatR;

namespace FeeManagerApplication.Finance.Commands.RemoveBill
{
    public record RemoveBillCommand(string StudentNumber, Guid BillId) : IRequest<bool>;
}
