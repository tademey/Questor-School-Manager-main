using FeeManagerDomain.Common;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Finance.Events;
using MediatR;

namespace FeeManagerApplication.Finance.EventHandlers
{
    /// <summary>
    /// Creates a FinancialTransaction ledger entry (BillAmountChanged) when a bill amount is updated.
    /// The Delta amount captures the net change — positive means more debt, negative means less.
    /// </summary>
    public class BillAmountChangedEventHandler : INotificationHandler<BillAmountChangedEvent>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IFinancialTransactionRepository _transactionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public BillAmountChangedEventHandler(
            IStudentAccountRepository accountRepository,
            IFinancialTransactionRepository transactionRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(BillAmountChangedEvent notification, CancellationToken cancellationToken)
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
                transactionType: TransactionType.BillAmountChanged,
                description: $"{(notification.IsServiceBill ? "Service bill" : "Bill")} amount changed: {notification.Description} ({notification.OldAmount.Amount:F2} → {notification.NewAmount.Amount:F2})",
                amount: notification.Delta,
                notes: $"Old: {notification.OldAmount.Amount:F2}, New: {notification.NewAmount.Amount:F2}");

            await _transactionRepository.AddAsync(transaction);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
