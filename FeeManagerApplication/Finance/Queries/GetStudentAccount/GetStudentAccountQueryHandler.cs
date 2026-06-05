using FeeManagerApplication.Finance.DTOs;
using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetStudentAccount
{
    public class GetStudentAccountQueryHandler : IRequestHandler<GetStudentAccountQuery, StudentAccountDTO?>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IBillPaymentLineRepository _bplRepository;

        public GetStudentAccountQueryHandler(
            IStudentAccountRepository accountRepository,
            IBillPaymentLineRepository bplRepository)
        {
            _accountRepository = accountRepository;
            _bplRepository = bplRepository;
        }

        public async Task<StudentAccountDTO?> Handle(
            GetStudentAccountQuery request,
            CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByStudentNumberAsync(request.StudentNumber);
            if (account == null) return null;

            var bpls = await _bplRepository.GetAllForStudentAccountAsync(account.Id);

            var dto = new StudentAccountDTO
            {
                ID = account.Id,
                StudentID = account.StudentId,
                StudentNumber = account.StudentNumber.Value,
                StudentFirstName = account.Student?.Name.FirstName ?? string.Empty,
                StudentLastName = account.Student?.Name.LastName ?? string.Empty,
                Balance = account.Balance.Amount,
                CreatedDate = account.CreatedDate,
                IsActive = account.IsActive,
                GradeID = account.Student?.GradeId,
                GradeName = account.Student?.Grade?.GradeName ?? string.Empty,
                BillPaymentLinesCount = bpls.Count(),
                TotalBilled = bpls.Sum(b => b.Bills.Sum(bill => bill.OriginalAmount)),
                TotalPaid = bpls.Sum(b => b.TotalPaid),
                TotalRefunds = bpls.Sum(b => b.TotalRefunds),
                TotalWaived = bpls.Sum(b => b.Bills.Sum(bill => bill.WaivedAmount)),
                TotalOutstandingAfterWaiver = bpls.Sum(b => b.Bills.Sum(bill => bill.NetAmount)) - bpls.Sum(b => b.TotalPaid) + bpls.Sum(b => b.TotalRefunds),
            };

            return dto;
        }
    }
}
