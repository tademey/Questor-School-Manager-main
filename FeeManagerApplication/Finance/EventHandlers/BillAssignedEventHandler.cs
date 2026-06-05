using FeeManagerDomain.Common;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Finance.Events;
using MediatR;

namespace FeeManagerApplication.Finance.EventHandlers
{
    /// <summary>
    /// Creates a FinancialTransaction ledger entry (BillAssigned) when a bill is added.
    /// Triggered after BillPaymentLine.AddBill() raises BillAddedEvent.
    /// </summary>
    public class BillAssignedEventHandler : INotificationHandler<BillAddedEvent>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IFinancialTransactionRepository _transactionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public BillAssignedEventHandler(
            IStudentAccountRepository accountRepository,
            IFinancialTransactionRepository transactionRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(BillAddedEvent notification, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByIdAsync(notification.AccountId);
            var studentName = account?.Student != null
                ? $"{account.Student.Name.LastName} {account.Student.Name.FirstName}"
                : "Unknown";
            var studentNumber = account?.StudentNumber.Value ?? "000000";
            var gradeId = account?.Student?.GradeId;

            // Bill assignments are debits — positive amount
            var description = notification.ServiceSubscriptionId.HasValue
                ? $"Service bill assigned: {notification.Description}"
                : $"Bill assigned: {notification.Description}";

            var transaction = FinancialTransaction.Create(
                tenantId: notification.TenantId,
                studentAccountId: notification.AccountId,
                studentName: studentName,
                studentNumber: studentNumber,
                gradeId: gradeId,
                academicTermId: notification.AcademicTermId,
                transactionType: TransactionType.BillAssigned,
                description: description,
                amount: notification.BillAmount);

            await _transactionRepository.AddAsync(transaction);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
