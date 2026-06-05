using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.BillSubscriptionForTerm;

public class BillSubscriptionForTermCommandHandler : IRequestHandler<BillSubscriptionForTermCommand, decimal>
{
    private readonly IServiceSubscriptionRepository _subscriptionRepository;
    private readonly IStudentServiceRepository _serviceRepository;
    private readonly IStudentAccountRepository _accountRepository;
    private readonly IBillPaymentLineRepository _bplRepository;
    private readonly IUnitOfWork _unitOfWork;

    public BillSubscriptionForTermCommandHandler(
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

    public async Task<decimal> Handle(BillSubscriptionForTermCommand request, CancellationToken cancellationToken)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(new ServiceSubscriptionId(request.SubscriptionId))
            ?? throw new InvalidOperationException($"Subscription {request.SubscriptionId} not found.");

        if (subscription.IsBilledForCurrentTerm)
            return 0m; // Idempotent — already billed

        if (subscription.Status != SubscriptionStatus.Active)
            throw new InvalidOperationException($"Cannot bill a subscription with status '{subscription.Status}'.");

        var service = await _serviceRepository.GetByIdAsync(subscription.StudentServiceId)
            ?? throw new InvalidOperationException($"Service {subscription.StudentServiceId} not found.");

        var effectivePrice = subscription.GetEffectivePrice(service.BasePrice, service.BillingRules);

        var account = await _accountRepository.GetByStudentIdAsync(subscription.StudentId)
            ?? throw new InvalidOperationException($"Account for student {subscription.StudentId} not found.");

        var bpl = await _bplRepository.GetForStudentAccountAndTermAsync(account.Id, subscription.AcademicTermId);
        bool isNewBpl = bpl == null;
        if (isNewBpl)
            bpl = BillPaymentLine.CreateBillPaymentLine(account.TenantId, account.Id, subscription.AcademicTermId);

        bpl!.AddBill(account.TenantId, service.Name, effectivePrice, subscription.AcademicTermId,
            serviceSubscriptionId: subscription.Id.Value);

        account.AdjustBalance(Money.Create(effectivePrice));
        subscription.MarkBilled(service.Name, effectivePrice);

        if (isNewBpl)
            await _bplRepository.AddAsync(bpl);
        else
            await _bplRepository.UpdateAsync(bpl);

        await _accountRepository.UpdateAsync(account);
        await _subscriptionRepository.UpdateAsync(subscription);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return effectivePrice;
    }
}
