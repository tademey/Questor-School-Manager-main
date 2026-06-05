using FeeManagerApplication.Finance.DTOs;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetStudentFees
{
    public class GetStudentFeesQueryHandler : IRequestHandler<GetStudentFeesQuery, StudentFeesDTO?>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IBillPaymentLineRepository _bplRepository;
        private readonly IAcademicPeriodRepository _academicPeriodRepository;
        private readonly IFinancialTransactionRepository _financialTransactionRepository;

        public GetStudentFeesQueryHandler(
            IStudentAccountRepository accountRepository,
            IBillPaymentLineRepository bplRepository,
            IAcademicPeriodRepository academicPeriodRepository,
            IFinancialTransactionRepository financialTransactionRepository)
        {
            _accountRepository = accountRepository;
            _bplRepository = bplRepository;
            _academicPeriodRepository = academicPeriodRepository;
            _financialTransactionRepository = financialTransactionRepository;
        }

        public async Task<StudentFeesDTO?> Handle(
            GetStudentFeesQuery request,
            CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByStudentNumberAsync(request.StudentNumber);
            if (account == null) return null;

            AcademicTermId? termId;
            AcademicTerm? term;
            if (request.TermId.HasValue)
            {
                termId = request.TermId.Value;
                term = await _academicPeriodRepository.GetTermByIdAsync(termId.Value);
            }
            else
            {
                term = await _academicPeriodRepository.GetCurrentTermAsync();
                termId = term?.Id;
            }

            var allBpls = await _bplRepository.GetAllForStudentAccountAsync(account.Id);
            var allTerms = await _academicPeriodRepository.GetAllTermsAsync();

            var bpl = termId.HasValue
                ? allBpls.FirstOrDefault(b => b.TermId == termId.Value)
                : null;

            var dto = new StudentFeesDTO
            {
                StudentNumber = account.StudentNumber.Value,
                StudentFullName = account.Student != null
                    ? $"{account.Student.Name.LastName} {account.Student.Name.FirstName}"
                    : account.StudentNumber.Value,
                GradeName = account.Student?.Grade?.GradeName ?? string.Empty,
                CurrentTermId = termId.HasValue ? (Guid)termId.Value : Guid.Empty,
                CurrentTermName = term?.TermName ?? string.Empty,
                SelectedTermId = termId.HasValue ? (Guid)termId.Value : Guid.Empty,
                TotalOutstanding = account.Balance.Amount,
                AvailableTerms = allTerms
                .Where(t => allBpls.Any(bpl => bpl.TermId == t.Id) || t.CurrentTerm)  // only include terms that are relevant to this student (i.e. have a BPL or are current term)
                .OrderByDescending(t => t.StartDate).Select(t => new TermOptionDTO
                {
                    TermId = (Guid)t.Id,
                    TermName = t.TermName,
                    AcademicYearName = t.AcademicYear?.YearName ?? string.Empty,
                    IsCurrent = t.CurrentTerm,
                    StartDate = t.StartDate
                }).ToList()
            };

            if (bpl != null)
            {
                dto.PreviousTermArrears = bpl.CarryForward;

                dto.CurrentTermFees = bpl.Bills.Select(b => new FeeItemDTO
                {
                    BillId = b.Id,
                    BillPaymentLineId = (Guid)bpl.Id,
                    Description = b.Description,
                    Amount = b.OriginalAmount,
                    WaivedAmount = b.WaivedAmount,
                    DateAssigned = b.CreatedDate,
                    TermName = term?.TermName ?? string.Empty,
                    ServiceSubscriptionId = b.ServiceSubscriptionId
                }).ToList();

                dto.CurrentTermTotalFees = bpl.TotalBill;
                dto.CurrentTermTotalPaid = bpl.TotalPaid;
                dto.CurrentTermBalance = bpl.Balance;
                dto.TotalWaived = bpl.Bills.Sum(b => b.WaivedAmount);
                dto.TotalOutstandingAfterWaiver = bpl.Bills.Sum(b => b.NetAmount) - bpl.TotalPaid + bpl.TotalRefunds;

                // Build transactions list from the FinancialTransaction ledger (source of truth)
                var termName = term != null
                    ? $"{term.TermName} ({(term.AcademicYear?.YearName ?? string.Empty)})"
                    : string.Empty;

                var allLedgerEntries = await _financialTransactionRepository
                    .GetByStudentNumberAsync(account.StudentNumber.Value);

                var termEntries = termId.HasValue
                    ? allLedgerEntries
                        .Where(ft => ft.AcademicTermId == termId.Value)
                        .OrderBy(ft => ft.TransactionDate)
                        .ToList()
                    : allLedgerEntries.OrderBy(ft => ft.TransactionDate).ToList();

                var transactions = new List<StudentTransactionDTO>();

                // Opening balance carry-forward row
                if (bpl.CarryForward != 0)
                {
                    transactions.Add(new StudentTransactionDTO
                    {
                        Type = "BalanceCarryForward",
                        Narrative = bpl.CarryForward < 0 ? "Balance carried forward: credit from previous term" : "Balance carried forward: arrears from previous term",
                        Amount = bpl.CarryForward,
                        RunningBalance = bpl.CarryForward,
                        Date = term?.StartDate ?? DateTime.MinValue,
                        ShowAction = false,
                        AcademicPeriod = termName
                    });
                }

                decimal runningBalance = bpl.CarryForward;
                foreach (var ft in termEntries)
                {
                    runningBalance += ft.Amount.Amount;
                    transactions.Add(new StudentTransactionDTO
                    {
                        Type = ft.TransactionType.ToString(),
                        Narrative = ft.Description,
                        Amount = ft.Amount.Amount,
                        RunningBalance = runningBalance,
                        Date = ft.TransactionDate,
                        ShowAction = ft.TransactionType.ToString() == "Payment" ? true : false,
                        AcademicPeriod = termName,
                        PaymentReference = ft.TransactionType.ToString() == "Payment" ? ft.ReferenceNumber : null
                    });
                }

                dto.Transactions = transactions;
            }

            return dto;
        }
    }
}
