using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.StudentServices;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.RenewSubscriptionsForTerm;

public class RenewSubscriptionsForTermCommandHandler : IRequestHandler<RenewSubscriptionsForTermCommand, int>
{
    private readonly IServiceSubscriptionRepository _subscriptionRepository;
    private readonly IStudentServiceRepository _serviceRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITenantContext _tenantContext;

    public RenewSubscriptionsForTermCommandHandler(
        IServiceSubscriptionRepository subscriptionRepository,
        IStudentServiceRepository serviceRepository,
        IUnitOfWork unitOfWork,
        ITenantContext tenantContext)
    {
        _subscriptionRepository = subscriptionRepository;
        _serviceRepository = serviceRepository;
        _unitOfWork = unitOfWork;
        _tenantContext = tenantContext;
    }

    public async Task<int> Handle(RenewSubscriptionsForTermCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.CurrentTenantId
            ?? throw new InvalidOperationException("No tenant context available.");

        var fromTermId = new AcademicTermId(request.FromTermId);
        var toTermId = new AcademicTermId(request.ToTermId);

        StudentServiceId? serviceIdFilter = request.StudentServiceId.HasValue
            ? new StudentServiceId(request.StudentServiceId.Value)
            : null;

        var sourceSubscriptions = await _subscriptionRepository.GetActiveByTermAsync(fromTermId, tenantId, serviceIdFilter);
        var existingToTermSubscriptions = await _subscriptionRepository.GetAllByTermAsync(toTermId, tenantId, serviceIdFilter);

        // Index existing subscriptions in target term to detect duplicates
        var existingKeys = existingToTermSubscriptions
            .Where(s => s.Status == SubscriptionStatus.Active)
            .Select(s => (s.StudentId, s.StudentServiceId))
            .ToHashSet();

        int created = 0;

        foreach (var source in sourceSubscriptions)
        {
            var key = (source.StudentId, source.StudentServiceId);
            if (existingKeys.Contains(key))
                continue; // Already has active subscription in target term

            var service = await _serviceRepository.GetByIdAsync(source.StudentServiceId);
            if (service == null)
                continue;

            // Re-evaluate price from rules only — do not carry forward CustomPrice
            var effectivePrice = source.GetEffectivePrice(service.BasePrice, service.BillingRules);

            var renewal = ServiceSubscription.Create(
                tenantId: tenantId,
                studentId: source.StudentId,
                studentServiceId: source.StudentServiceId,
                academicTermId: toTermId,
                startDate: DateTime.UtcNow,
                subscribedBy: "Renewal",
                serviceName: service.Name,
                serviceCategory: service.Category,
                effectivePrice: effectivePrice,
                conditionKey: source.ConditionKey,
                subscriptionLabel: source.SubscriptionLabel,
                customPrice: null); // Never carry forward CustomPrice on renewal

            await _subscriptionRepository.AddAsync(renewal);
            created++;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return created;
    }
}
