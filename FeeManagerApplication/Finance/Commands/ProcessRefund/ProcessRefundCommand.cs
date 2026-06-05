using MediatR;

namespace FeeManagerApplication.Finance.Commands.ProcessRefund
{
    public record ProcessRefundCommand(
        string StudentNumber,
        decimal Amount,
        string Reason,
        Guid? TermId = null   // null = use current academic term
    ) : IRequest<bool>;
}
