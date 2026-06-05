using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using FeeManagerDomain.StudentServices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FeeManagerApplication.StudentServices.Commands.ReinstateSubscription;

public class ReinstateSubscriptionCommandHandler : IRequestHandler<ReinstateSubscriptionCommand>
{
    private readonly IServiceSubscriptionRepository _subscriptionRepository;
    private readonly IStudentServiceRepository _serviceRepository;
    private readonly IStudentAccountRepository _accountRepository;
    private readonly IBillPaymentLineRepository _bplRepository;
    private readonly IAcademicPeriodRepository _academicPeriodRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ReinstateSubscriptionCommandHandler> _logger;

    public ReinstateSubscriptionCommandHandler(
        IServiceSubscriptionRepository subscriptionRepository,
        IStudentServiceRepository serviceRepository,
        IStudentAccountRepository accountRepository,
        IBillPaymentLineRepository bplRepository,
        IAcademicPeriodRepository academicPeriodRepository,
        IUnitOfWork unitOfWork,
        ILogger<ReinstateSubscriptionCommandHandler> logger)
    {
        _subscriptionRepository = subscriptionRepository;
        _serviceRepository = serviceRepository;
        _accountRepository = accountRepository;
        _bplRepository = bplRepository;
        _academicPeriodRepository = academicPeriodRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task Handle(ReinstateSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(new ServiceSubscriptionId(request.SubscriptionId))
            ?? throw new InvalidOperationException($"Subscription {request.SubscriptionId} not found.");

        subscription.Reinstate();
        await _subscriptionRepository.UpdateAsync(subscription);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Recreate the service bill if it was deleted while suspended/terminated
        var currentTerm = await _academicPeriodRepository.GetCurrentTermAsync();
        if (currentTerm == null)
        {
            _logger.LogWarning("No active academic term found. Skipping bill recreation for reinstated subscription {SubscriptionId}.", request.SubscriptionId);
            return;
        }

        var account = await _accountRepository.GetByStudentIdAsync(subscription.StudentId);
        if (account == null)
        {
            _logger.LogWarning("No account found for student {StudentId}. Skipping bill recreation.", subscription.StudentId);
            return;
        }

        var bpl = await _bplRepository.GetForStudentAccountAndTermAsync(account.Id, currentTerm.Id);
        if (bpl == null)
        {
            _logger.LogWarning("No bill payment line found for account {AccountId} in term {TermId}. Skipping bill recreation.", account.Id, currentTerm.Id);
            return;
        }

        // Skip if a bill for this subscription already exists in the current term
        if (bpl.Bills.Any(b => b.ServiceSubscriptionId == subscription.Id.Value))
            return;

        var service = await _serviceRepository.GetByIdAsync(subscription.StudentServiceId);
        var effectivePrice = subscription.GetEffectivePrice(
            service?.BasePrice ?? 0m,
            service?.BillingRules);

        bpl.AddBill(account.TenantId, service?.Name ?? "Service", effectivePrice, currentTerm.Id,
            serviceSubscriptionId: subscription.Id.Value);
        account.AdjustBalance(Money.Create(effectivePrice));

        await _bplRepository.UpdateAsync(bpl);
        await _accountRepository.UpdateAsync(account);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
