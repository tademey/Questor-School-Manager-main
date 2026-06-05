using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Finance.Events;
using MediatR;

namespace FeeManagerApplication.Finance.EventHandlers
{
    /// <summary>
    /// Creates a FinancialTransaction ledger entry (RefundIssued) when a refund is processed.
    /// Triggered after BillPaymentLine.MakeRefund() raises RefundProcessedEvent.
    /// </summary>
    public class RefundProcessedEventHandler : INotificationHandler<RefundProcessedEvent>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IFinancialTransactionRepository _transactionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RefundProcessedEventHandler(
            IStudentAccountRepository accountRepository,
            IFinancialTransactionRepository transactionRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(RefundProcessedEvent notification, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByIdAsync(notification.AccountId);
            var studentName = account?.Student != null
                ? $"{account.Student.Name.LastName} {account.Student.Name.FirstName}"
                : notification.StudentNumber.Value;

            var gradeId = account?.Student?.GradeId;

            // Refunds are debits — positive amount (student receives cash, reduces credit balance)
            var transaction = FinancialTransaction.Create(
                tenantId: notification.TenantId,
                studentAccountId: notification.AccountId,
                studentName: studentName,
                studentNumber: notification.StudentNumber.Value,
                gradeId: gradeId,
                academicTermId: notification.AcademicTermId,
                transactionType: TransactionType.RefundIssued,
                description: $"Refund: {notification.Reason}",
                amount: notification.RefundAmount,
                paymentMode: null,
                notes: $"Refund processed — {notification.Reason}");

            await _transactionRepository.AddAsync(transaction);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
