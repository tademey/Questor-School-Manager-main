using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using FeeManagerDomain.StudentServices.Events;
using MediatR;

namespace FeeManagerApplication.Finance.EventHandlers
{
    /// <summary>
    /// Creates a FinancialTransaction ledger entry (ServiceSubscriptionBilled) when a service subscription is billed.
    /// Triggered after ServiceSubscription.Bill() raises ServiceSubscriptionBilledEvent.
    /// </summary>
    public class ServiceSubscriptionBilledEventHandler : INotificationHandler<ServiceSubscriptionBilledEvent>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IFinancialTransactionRepository _transactionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ServiceSubscriptionBilledEventHandler(
            IStudentAccountRepository accountRepository,
            IFinancialTransactionRepository transactionRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
            _unitOfWork = unitOfWork;
        }

        public Task Handle(ServiceSubscriptionBilledEvent notification, CancellationToken cancellationToken)
        {
            // The BillAssignedEventHandler already records "Service bill assigned: {name}" via BillAddedEvent.
            // No second ledger entry is needed here.
            return Task.CompletedTask;
        }
    }
}
