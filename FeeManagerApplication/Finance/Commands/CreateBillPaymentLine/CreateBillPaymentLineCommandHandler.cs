using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.CreateBillPaymentLine;

public class CreateBillPaymentLineCommandHandler : IRequestHandler<CreateBillPaymentLineCommand, Guid>
{
    private readonly IBillPaymentLineRepository _paymentLineRepository;
    private readonly IStudentAccountRepository _accountRepository;
    private readonly IFinancialTransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateBillPaymentLineCommandHandler(
        IBillPaymentLineRepository paymentLineRepository,
        IStudentAccountRepository accountRepository,
        IFinancialTransactionRepository transactionRepository,
        IUnitOfWork unitOfWork)
    {
        _paymentLineRepository = paymentLineRepository;
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateBillPaymentLineCommand request, CancellationToken cancellationToken)
    {
        var currentPaymentLine = await _paymentLineRepository.GetCurrentByStudentAccountAsync(new StudentAccountId(request.studentAccountId));
        (Money Amount, CarryForwardType Type)? carryForwardData = null;
        if (currentPaymentLine != null)
        {
            carryForwardData = currentPaymentLine.GenerateBalanceCarryForward();
            currentPaymentLine.NotCurrent();
            await _paymentLineRepository.UpdateAsync(currentPaymentLine);
        }

        var termId = new AcademicTermId(request.termId);
        var newPaymentLine = BillPaymentLine.CreateBillPaymentLine(request.tenantId, new StudentAccountId(request.studentAccountId), termId);
        if (carryForwardData.HasValue)
        {
            newPaymentLine.AddCarryForward(carryForwardData.Value.Amount, carryForwardData.Value.Type);

            var account = await _accountRepository.GetByIdAsync(new StudentAccountId(request.studentAccountId));
            if (account != null)
            {
                var cfAmount = carryForwardData.Value.Amount;
                var cfType = carryForwardData.Value.Type;
                var studentName = account.Student != null
                    ? $"{account.Student.Name.LastName} {account.Student.Name.FirstName}"
                    : account.StudentNumber.Value;
                var description = cfType == CarryForwardType.Arrears
                    ? $"Balance carried forward: arrears of {cfAmount.Amount:F2} from previous term"
                    : $"Balance carried forward: credit of {Math.Abs(cfAmount.Amount):F2} from previous term";

                var ledgerEntry = FinancialTransaction.Create(
                    tenantId: request.tenantId,
                    studentAccountId: new StudentAccountId(request.studentAccountId),
                    studentName: studentName,
                    studentNumber: account.StudentNumber.Value,
                    gradeId: account.Student?.GradeId,
                    academicTermId: termId,
                    transactionType: TransactionType.BalanceCarryForward,
                    description: description,
                    amount: cfAmount);

                await _transactionRepository.AddAsync(ledgerEntry);
            }
        }

        await _paymentLineRepository.AddAsync(newPaymentLine);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return newPaymentLine.Id.Value;
    }
}
