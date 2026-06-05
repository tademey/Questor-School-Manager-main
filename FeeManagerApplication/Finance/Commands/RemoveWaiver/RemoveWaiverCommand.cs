using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.RemoveWaiver
{
    /// <summary>
    /// Removes a fee waiver from a bill, restoring the waived amount to the student's balance.
    /// </summary>
    public record RemoveWaiverCommand(
        string StudentNumber,
        BillPaymentLineId BillPaymentLineId,
        BillId BillId,
        FeeWaiverId WaiverId) : IRequest<bool>;
}
