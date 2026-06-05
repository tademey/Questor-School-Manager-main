using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.UpdateSubscriptionCustomPrice;

public class UpdateSubscriptionCustomPriceCommandHandler : IRequestHandler<UpdateSubscriptionCustomPriceCommand>
{
    private readonly IServiceSubscriptionRepository _subscriptionRepository;
    private readonly IStudentServiceRepository _serviceRepository;
    private readonly IStudentAccountRepository _accountRepository;
    private readonly IBillPaymentLineRepository _bplRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSubscriptionCustomPriceCommandHandler(
        IServiceSubscriptionRepository subscriptionRepository,
        IStudentServiceRepository serviceRepository,
        IStudentAccountRepository accountRepository,
        IBillPaymentLineRepository bplRepository,
        IUnitOfWork unitOfWork)
    {
        _subscriptionRepository = subscriptionRepository;
        _serviceRepository = serviceRepository;
        _accountRepository = accountRepository;
        _bplRepository = bplRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateSubscriptionCustomPriceCommand request, CancellationToken cancellationToken)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(new ServiceSubscriptionId(request.SubscriptionId))
            ?? throw new InvalidOperationException($"Subscription {request.SubscriptionId} not found.");

        if (subscription.IsBilledForCurrentTerm)
        {
            var service = await _serviceRepository.GetByIdAsync(subscription.StudentServiceId)
                ?? throw new InvalidOperationException($"Service {subscription.StudentServiceId} not found.");

            // Compute new effective price with the incoming custom price applied
            decimal newEffectivePrice;
            if (request.CustomPrice.HasValue)
            {
                newEffectivePrice = request.CustomPrice.Value;
            }
            else
            {
                var matchingRule = service.BillingRules
                    .Where(r => r.IsActive && r.AppliesTo(subscription.ConditionKey))
                    .OrderBy(r => r.Priority)
                    .FirstOrDefault();
                newEffectivePrice = matchingRule != null
                    ? matchingRule.CalculatePrice(service.BasePrice)
                    : service.BasePrice;
            }

            var account = await _accountRepository.GetByStudentIdAsync(subscription.StudentId)
                ?? throw new InvalidOperationException($"Account for student {subscription.StudentId} not found.");

            var bpl = await _bplRepository.GetForStudentAccountAndTermAsync(account.Id, subscription.AcademicTermId);
            if (bpl != null)
            {
                var existingBill = bpl.Bills.FirstOrDefault(b => b.ServiceSubscriptionId == subscription.Id.Value);
                if (existingBill != null)
                {
                    var oldAmount = existingBill.NetAmount;
                    bpl.UpdateBill(existingBill.Id, existingBill.Description, newEffectivePrice);
                    account.AdjustBalance(Money.Create(newEffectivePrice - oldAmount));
                    await _bplRepository.UpdateAsync(bpl);
                    await _accountRepository.UpdateAsync(account);
                }
            }
        }

        subscription.UpdateCustomPrice(request.CustomPrice);

        await _subscriptionRepository.UpdateAsync(subscription);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
