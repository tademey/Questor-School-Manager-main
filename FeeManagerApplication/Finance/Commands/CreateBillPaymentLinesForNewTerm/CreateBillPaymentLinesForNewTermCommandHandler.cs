using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.CreateBillPaymentLinesForNewTerm
{
    public class CreateBillPaymentLinesForNewTermCommandHandler
        : IRequestHandler<CreateBillPaymentLinesForNewTermCommand, int>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IBillPaymentLineRepository _bplRepository;
        private readonly IFinancialTransactionRepository _transactionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateBillPaymentLinesForNewTermCommandHandler(
            IStudentAccountRepository accountRepository,
            IBillPaymentLineRepository bplRepository,
            IFinancialTransactionRepository transactionRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _bplRepository = bplRepository;
            _transactionRepository = transactionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(
            CreateBillPaymentLinesForNewTermCommand request,
            CancellationToken cancellationToken)
        {
            if (request.TermId == default)
                throw new ArgumentException("Term ID must be valid");

            var newTermId = new AcademicTermId(request.TermId);
            var activeAccounts = await _accountRepository.GetAllActiveAccountsAsync();
            int createdCount = 0;

            foreach (var account in activeAccounts)
            {
                var existing = await _bplRepository.GetForStudentAccountAndTermAsync(account.Id, newTermId);

                if (existing != null)
                    continue;

                var current = await _bplRepository.GetCurrentByStudentAccountAsync(account.Id);
                (Money Amount, CarryForwardType Type)? carryForwardData = null;

                if (current != null)
                {
                    carryForwardData = current.GenerateBalanceCarryForward();
                    current.NotCurrent();
                    await _bplRepository.UpdateAsync(current);
                }

                var newBpl = BillPaymentLine.CreateBillPaymentLine(account.TenantId, account.Id, newTermId);
                if (carryForwardData.HasValue)
                {
                    newBpl.AddCarryForward(carryForwardData.Value.Amount, carryForwardData.Value.Type);

                    // Ledger entry for the carry-forward
                    var studentName = account.Student != null
                        ? $"{account.Student.Name.LastName} {account.Student.Name.FirstName}"
                        : account.StudentNumber.Value;
                    var gradeId = account.Student?.GradeId;
                    var cfAmount = carryForwardData.Value.Amount;
                    var cfType = carryForwardData.Value.Type;
                    var description = cfType == CarryForwardType.Arrears
                        ? $"Balance carried forward: arrears of {cfAmount.Amount:F2} from previous term"
                        : $"Balance carried forward: credit of {Math.Abs(cfAmount.Amount):F2} from previous term";

                    var ledgerEntry = FinancialTransaction.Create(
                        tenantId: account.TenantId,
                        studentAccountId: account.Id,
                        studentName: studentName,
                        studentNumber: account.StudentNumber.Value,
                        gradeId: gradeId,
                        academicTermId: newTermId,
                        transactionType: TransactionType.BalanceCarryForward,
                        description: description,
                        amount: cfAmount);

                    await _transactionRepository.AddAsync(ledgerEntry);
                }

                await _bplRepository.AddAsync(newBpl);
                createdCount++;
            }

            if (createdCount > 0)
                await _unitOfWork.SaveChangesAsync(cancellationToken);

            return createdCount;
        }
    }
}
