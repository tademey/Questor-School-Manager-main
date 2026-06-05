using FeeManagerDomain.Common;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Finance.Events;
using MediatR;

namespace FeeManagerApplication.Finance.EventHandlers
{
    /// <summary>
    /// Creates a FinancialTransaction ledger entry (BillRemoved) when a bill is removed.
    /// The amount is negative — reversing the original debit.
    /// </summary>
    public class BillRemovedEventHandler : INotificationHandler<BillRemovedEvent>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IFinancialTransactionRepository _transactionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public BillRemovedEventHandler(
            IStudentAccountRepository accountRepository,
            IFinancialTransactionRepository transactionRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(BillRemovedEvent notification, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByIdAsync(notification.AccountId);
            var studentName = account?.Student != null
                ? $"{account.Student.Name.LastName} {account.Student.Name.FirstName}"
                : "Unknown";
            var studentNumber = account?.StudentNumber.Value ?? "000000";
            var gradeId = account?.Student?.GradeId;

            // Removing a bill is a credit — negative amount reverses the original debit
            var transaction = FinancialTransaction.Create(
                tenantId: notification.TenantId,
                studentAccountId: notification.AccountId,
                studentName: studentName,
                studentNumber: studentNumber,
                gradeId: gradeId,
                academicTermId: notification.AcademicTermId,
                transactionType: TransactionType.BillRemoved,
                description: $"{(notification.IsServiceBill ? "Service bill" : "Bill")} removed: {notification.Description}",
                amount: notification.BillAmount.Multiply(-1));

            await _transactionRepository.AddAsync(transaction);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
