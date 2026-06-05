using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.ApplyFeeWaiver
{
    /// <summary>
    /// Applies a fee waiver to a specific bill.
    /// The bill must exist within the given BillPaymentLine.
    /// </summary>
    public record ApplyFeeWaiverCommand(
        string StudentNumber,
        BillPaymentLineId BillPaymentLineId,
        BillId BillId,
        WaiverType WaiverType,
        WaiverBasis WaiverBasis,
        string Reason,
        decimal? FixedAmount = null,
        decimal? Percentage = null
    ) : IRequest<bool>;
}
