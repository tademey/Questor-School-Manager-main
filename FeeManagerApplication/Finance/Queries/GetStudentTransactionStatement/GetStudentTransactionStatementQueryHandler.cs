using FeeManagerApplication.Finance.DTOs;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Finance;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetStudentTransactionStatement
{
    public class GetStudentTransactionStatementQueryHandler
        : IRequestHandler<GetStudentTransactionStatementQuery, TransactionStatementDTO?>
    {
        private readonly IFinancialTransactionRepository _financialTransactionRepository;
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IAcademicPeriodRepository _academicPeriodRepository;
        private readonly IBillPaymentLineRepository _billPaymentLineRepository;
        private readonly ITenantContext _tenantContext;

        public GetStudentTransactionStatementQueryHandler(
            IFinancialTransactionRepository financialTransactionRepository,
            IStudentAccountRepository accountRepository,
            IAcademicPeriodRepository academicPeriodRepository,
            IBillPaymentLineRepository billPaymentLineRepository,
            ITenantContext tenantContext)
        {
            _financialTransactionRepository = financialTransactionRepository;
            _accountRepository = accountRepository;
            _academicPeriodRepository = academicPeriodRepository;
            _billPaymentLineRepository = billPaymentLineRepository;
            _tenantContext = tenantContext;
        }

        public async Task<TransactionStatementDTO?> Handle(
            GetStudentTransactionStatementQuery request,
            CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByStudentNumberAsync(request.StudentNumber);
            if (account == null) return null;

            // One DB call — load all ledger entries for this student
            var allEntries = (await _financialTransactionRepository
                .GetByStudentNumberAsync(request.StudentNumber))
                .OrderBy(ft => ft.TransactionDate)
                .ToList();

            var allTerms = await _academicPeriodRepository.GetAllTermsAsync();
            var termLookup = allTerms.ToDictionary(
                t => (Guid)t.Id,
                t => t.TermFullName ?? t.TermName);

            string termName;
            decimal openingBalance;
            List<FinancialTransaction> displayEntries;
             var lines = new List<TransactionStatementLineDTO>();

            if (request.AllTerms || !request.TermId.HasValue)
            {
                // All terms: opening balance = 0, all entries displayed
                openingBalance = 0;
                displayEntries = allEntries;
                termName = "All Terms";
            }
            else
            {
                var selectedTerm = allTerms.FirstOrDefault(t => (Guid)t.Id == request.TermId.Value);
                termName = selectedTerm != null
                    ? (selectedTerm.TermFullName ?? selectedTerm.TermName)
                    : request.TermId.Value.ToString();

                // Opening balance = sum of all transactions before the term's start date
                openingBalance = selectedTerm != null // check why not computing opening balance of remove
                    ? allEntries
                        .Where(ft => ft.TransactionDate < selectedTerm.StartDate)
                        .Sum(ft => ft.Amount.Amount)
                    : 0;

                // Display only entries for this specific term
                var termId = new AcademicTermId(request.TermId.Value);
                displayEntries = allEntries
                    .Where(ft => ft.AcademicTermId == termId)
                    .ToList();

                var bpl = await _billPaymentLineRepository.GetForStudentAccountAndTermAsync(account.Id, new AcademicTermId(request.TermId.Value));
                if (bpl != null && bpl.CarryForward != 0)
                {
                    // lines.Add(new TransactionStatementLineDTO
                    // {
                    //     Date = selectedTerm?.StartDate ?? DateTime.MinValue,
                    //     TransactionType = "BalanceCarryForward",
                    //     Narration = bpl.CarryForward < 0 ? "Balance carried forward: credit from previous term" : "Balance carried forward: arrears from previous term",
                    //     DebitAmount = bpl.CarryForward > 0 ? bpl.CarryForward : 0,
                    //     CreditAmount = bpl.CarryForward < 0 ? -bpl.CarryForward : 0,
                    //     RunningBalance = bpl.CarryForward,
                    //     PaymentMode = null
                    // });
                    
                    openingBalance = bpl.CarryForward; // override opening balance to reflect actual carry-forward from BPL, which may differ from sum of transactions if there were manual adjustments or waivers
                }
            }

            // Compute running balance starting from opening balance
           
            decimal runningBalance = openingBalance;

            foreach (var ft in displayEntries)
            {
                runningBalance += ft.Amount.Amount;
                lines.Add(new TransactionStatementLineDTO
                {
                    Date = ft.TransactionDate,
                    TransactionType = ft.TransactionType.ToString(),
                    Narration = ft.Description,
                    DebitAmount = ft.Amount.Amount > 0 ? ft.Amount.Amount : 0,
                    CreditAmount = ft.Amount.Amount < 0 ? -ft.Amount.Amount : 0,
                    RunningBalance = runningBalance,
                    PaymentMode = ft.PaymentMode?.ToString()
                });
            }

            var availableTerms = allTerms
                .OrderByDescending(t => t.StartDate)
                .Select(t => new TermOptionDTO
                {
                    TermId = (Guid)t.Id,
                    TermName = t.TermName,
                    AcademicYearName = t.AcademicYear?.YearName ?? string.Empty,
                    IsCurrent = t.CurrentTerm,
                    StartDate = t.StartDate
                }).ToList();

            return new TransactionStatementDTO
            {
                StudentNumber = account.StudentNumber.Value,
                StudentFullName = account.Student != null
                    ? $"{account.Student.Name.LastName} {account.Student.Name.FirstName}"
                    : account.StudentNumber.Value,
                GradeName = account.Student?.Grade?.GradeName ?? string.Empty,
                SchoolName = _tenantContext.CurrentTenantName ?? string.Empty,
                TermName = termName,
                AllTerms = request.AllTerms || !request.TermId.HasValue,
                OpeningBalance = openingBalance,
                ClosingBalance = runningBalance,
                SelectedTermId = request.TermId,
                AvailableTerms = availableTerms,
                Transactions = lines,
                GeneratedDate = DateTime.UtcNow
            };
        }
    }
}
