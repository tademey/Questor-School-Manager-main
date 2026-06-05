using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.UpdateWaiver
{
    /// <summary>
    /// Updates an existing fee waiver on a bill. Adjusts the student's balance by the delta
    /// between old and new effective waiver amounts.
    /// </summary>
    public record UpdateWaiverCommand(
        string StudentNumber,
        BillPaymentLineId BillPaymentLineId,
        BillId BillId,
        FeeWaiverId WaiverId,
        WaiverType WaiverType,
        WaiverBasis WaiverBasis,
        string Reason,
        decimal? FixedAmount = null,
        decimal? Percentage = null) : IRequest<bool>;
}
