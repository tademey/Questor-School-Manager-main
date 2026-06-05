using FeeManagerDomain.Common;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Finance.Events;
using MediatR;

namespace FeeManagerApplication.Finance.EventHandlers
{
    /// <summary>
    /// Creates a FinancialTransaction ledger entry (WaiverModified) when a fee waiver is updated.
    /// Delta is signed: negative = waiver grew (more credit), positive = waiver shrank (less credit).
    /// </summary>
    public class FeeWaiverUpdatedEventHandler : INotificationHandler<FeeWaiverUpdatedEvent>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IFinancialTransactionRepository _transactionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public FeeWaiverUpdatedEventHandler(
            IStudentAccountRepository accountRepository,
            IFinancialTransactionRepository transactionRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(FeeWaiverUpdatedEvent notification, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByIdAsync(notification.AccountId);
            var studentName = account?.Student != null
                ? $"{account.Student.Name.LastName} {account.Student.Name.FirstName}"
                : "Unknown";
            var studentNumber = account?.StudentNumber.Value ?? "000000";
            var gradeId = account?.Student?.GradeId;

            var transaction = FinancialTransaction.Create(
                tenantId: notification.TenantId,
                studentAccountId: notification.AccountId,
                studentName: studentName,
                studentNumber: studentNumber,
                gradeId: gradeId,
                academicTermId: notification.AcademicTermId,
                transactionType: TransactionType.WaiverModified,
                description: $"Fee waiver updated: {notification.Reason}",
                amount: notification.Delta);

            await _transactionRepository.AddAsync(transaction);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
