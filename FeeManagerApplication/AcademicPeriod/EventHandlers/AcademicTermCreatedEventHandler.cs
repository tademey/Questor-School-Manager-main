using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.AcademicPeriod.Events;
using FeeManagerDomain.Common;
using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.EventHandlers
{
    /// <summary>
    /// Creates BillPaymentLines for all active student accounts when a new academic term is created.
    /// This runs after SaveChanges as a domain event handler, replacing the try/catch BPL creation
    /// in the old AcademicPeriodAppService.NewAcademicTerm. Failures here roll back the whole operation.
    /// </summary>
    public class AcademicTermCreatedEventHandler : INotificationHandler<AcademicTermCreatedEvent>
    {
        private readonly IStudentAccountRepository _studentAccountRepository;
        private readonly IBillPaymentLineRepository _billPaymentLineRepository;
        private readonly IFinancialTransactionRepository _transactionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AcademicTermCreatedEventHandler(
            IStudentAccountRepository studentAccountRepository,
            IBillPaymentLineRepository billPaymentLineRepository,
            IFinancialTransactionRepository transactionRepository,
            IUnitOfWork unitOfWork)
        {
            _studentAccountRepository = studentAccountRepository;
            _billPaymentLineRepository = billPaymentLineRepository;
            _transactionRepository = transactionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(AcademicTermCreatedEvent notification, CancellationToken cancellationToken)
        {
            var accounts = await _studentAccountRepository.GetAllActiveAccountsAsync();

            foreach (var account in accounts)
            {
                var existing = await _billPaymentLineRepository.GetCurrentByStudentAccountAsync(account.Id);

                if (existing == null)
                {
                    var bpl = BillPaymentLine.CreateBillPaymentLine(account.TenantId, account.Id, notification.TermId);
                    await _billPaymentLineRepository.AddAsync(bpl);
                }
                else
                {
                    var carryForwardData = existing.GenerateBalanceCarryForward();
                    existing.NotCurrent();
                    await _billPaymentLineRepository.UpdateAsync(existing);

                    var newBpl = BillPaymentLine.CreateBillPaymentLine(account.TenantId, account.Id, notification.TermId);
                    if (carryForwardData.HasValue)
                    {
                        newBpl.AddCarryForward(carryForwardData.Value.Amount, carryForwardData.Value.Type);
                    }
                    
                    await _billPaymentLineRepository.AddAsync(newBpl);
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
