using FeeManagerApplication.Finance.DTOs;
using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetPaymentHistory
{
    public class GetPaymentHistoryQueryHandler
        : IRequestHandler<GetPaymentHistoryQuery, IEnumerable<PaymentTransactionDTO>>
    {
        private readonly IFinancialTransactionRepository _transactionRepository;

        public GetPaymentHistoryQueryHandler(IFinancialTransactionRepository transactionRepository)
            => _transactionRepository = transactionRepository;

        public async Task<IEnumerable<PaymentTransactionDTO>> Handle(
            GetPaymentHistoryQuery request,
            CancellationToken cancellationToken)
        {
            IEnumerable<FinancialTransaction> transactions;

            if (request.From.HasValue || request.To.HasValue)
            {
                var from = request.From ?? DateTime.MinValue;
                var to = request.To ?? DateTime.UtcNow;
                var byDate = await _transactionRepository.GetByDateRangeAsync(from, to);
                transactions = byDate.Where(t => t.StudentNumber == request.StudentNumber);
            }
            else
            {
                transactions = await _transactionRepository.GetByStudentNumberAsync(request.StudentNumber);
            }

            if (request.TermId.HasValue)
                transactions = transactions.Where(t => t.AcademicTermId == request.TermId.Value);

            return transactions.Select(t => new PaymentTransactionDTO
            {
                Id = t.Id.Value,
                StudentNumber = t.StudentNumber,
                StudentName = t.StudentName,
                Description = t.Description,
                Amount = t.Amount.Amount,
                TransactionType = t.TransactionType.ToString(),
                PaymentMode = t.PaymentMode?.ToString(),
                Status = t.Status.ToString(),
                ReferenceNumber = t.ReferenceNumber,
                Notes = t.Notes,
                TransactionDate = t.TransactionDate
            });
        }
    }
}
