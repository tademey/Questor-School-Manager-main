using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetTotalPaymentsForTerm
{
    public record GetTotalPaymentsForTermQuery(Guid TermId) : IRequest<decimal>;
}
