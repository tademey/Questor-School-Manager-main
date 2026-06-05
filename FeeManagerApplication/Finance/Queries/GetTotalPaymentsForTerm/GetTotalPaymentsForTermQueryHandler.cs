using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetTotalPaymentsForTerm
{
    public class GetTotalPaymentsForTermQueryHandler : IRequestHandler<GetTotalPaymentsForTermQuery, decimal>
    {
        private readonly IFinancialTransactionRepository _repository;

        public GetTotalPaymentsForTermQueryHandler(IFinancialTransactionRepository repository)
            => _repository = repository;

        public async Task<decimal> Handle(GetTotalPaymentsForTermQuery request, CancellationToken cancellationToken)
            => await _repository.GetTotalPaymentsForTermAsync(new AcademicTermId(request.TermId));
    }
}
