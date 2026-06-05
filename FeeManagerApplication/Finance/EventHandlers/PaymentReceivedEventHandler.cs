using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Finance.Events;
using MediatR;

namespace FeeManagerApplication.Finance.EventHandlers
{
    /// <summary>
    /// Creates a FinancialTransaction ledger entry (PaymentReceived) when a payment is received.
    /// Triggered after BillPaymentLine.AddPayment() raises PaymentReceivedEvent and
    /// FeeManagerDbContext dispatches it post-SaveChanges.
    /// </summary>
    public class PaymentReceivedEventHandler : INotificationHandler<PaymentReceivedEvent>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IFinancialTransactionRepository _transactionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PaymentReceivedEventHandler(
            IStudentAccountRepository accountRepository,
            IFinancialTransactionRepository transactionRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(PaymentReceivedEvent notification, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByIdAsync(notification.AccountId);
            var studentName = account?.Student != null
                ? $"{account.Student.Name.LastName} {account.Student.Name.FirstName}"
                : notification.StudentNumber.Value;

            var gradeId = account?.Student?.GradeId;

            // Payments are credits — negative amount (reduces debt)
            var transaction = FinancialTransaction.Create(
                tenantId: notification.TenantId,
                studentAccountId: notification.AccountId,
                studentName: studentName,
                studentNumber: notification.StudentNumber.Value,
                gradeId: gradeId,
                academicTermId: notification.AcademicTermId,
                transactionType: TransactionType.PaymentReceived,
                description: $"Payment received — {notification.PaymentMode}",
                amount: notification.PaymentAmount.Multiply(-1),
                paymentMode: notification.PaymentMode,
                referenceNumber: notification.PaymentReference);

            await _transactionRepository.AddAsync(transaction);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
