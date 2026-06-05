using FeeManagerApplication.Finance.DTOs;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetBillPaymentLines
{
    public record GetBillPaymentLinesQuery(string StudentNumber) : IRequest<IEnumerable<BillPaymentLineDTO>>;
}
