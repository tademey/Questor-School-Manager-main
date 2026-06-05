using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.RemoveBill
{
    public class RemoveBillCommandHandler : IRequestHandler<RemoveBillCommand, bool>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IBillPaymentLineRepository _bplRepository;
        private readonly IServiceSubscriptionRepository _subscriptionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RemoveBillCommandHandler(
            IStudentAccountRepository accountRepository,
            IBillPaymentLineRepository bplRepository,
            IServiceSubscriptionRepository subscriptionRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _bplRepository = bplRepository;
            _subscriptionRepository = subscriptionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(RemoveBillCommand request, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByStudentNumberAsync(request.StudentNumber)
                ?? throw new InvalidOperationException($"Account not found for student: {request.StudentNumber}");

            var billPaymentLines = await _bplRepository.GetAllForStudentAccountAsync(account.Id);
            var billId = new BillId(request.BillId);
            var bpl = billPaymentLines.FirstOrDefault(b => b.Bills.Any(bill => bill.Id == billId))
                ?? throw new InvalidOperationException($"Bill {request.BillId} not found for student: {request.StudentNumber}");

            var bill = bpl.Bills.First(b => b.Id == billId);

            // Guard: cannot delete a service bill while its subscription is active
            if (bill.ServiceSubscriptionId.HasValue)
            {
                var subscription = await _subscriptionRepository.GetByIdAsync(
                    new ServiceSubscriptionId(bill.ServiceSubscriptionId.Value));
                if (subscription?.Status == SubscriptionStatus.Active)
                    throw new InvalidOperationException(
                        "Cannot delete a bill for an active service subscription. Suspend or terminate the subscription first.");
            }

            var billAmount = bill.NetAmount; // net: balance was already reduced by waivers when they were applied
            bpl.RemoveBill(billId);
            account.AdjustBalance(Money.Create(-billAmount));

            await _bplRepository.UpdateAsync(bpl);
            await _accountRepository.UpdateAsync(account);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
