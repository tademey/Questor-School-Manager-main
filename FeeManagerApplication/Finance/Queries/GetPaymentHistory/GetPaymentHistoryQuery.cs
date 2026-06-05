using FeeManagerApplication.Finance.DTOs;
using FeeManagerDomain.AcademicPeriod;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetPaymentHistory
{
    public record GetPaymentHistoryQuery(
        string StudentNumber,
        AcademicTermId? TermId = null,
        DateTime? From = null,
        DateTime? To = null
    ) : IRequest<IEnumerable<PaymentTransactionDTO>>;
}
