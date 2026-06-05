using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.StudentServices;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.ResetSubscriptionBillingFlags;

public class ResetSubscriptionBillingFlagsCommandHandler : IRequestHandler<ResetSubscriptionBillingFlagsCommand, int>
{
    private readonly IServiceSubscriptionRepository _subscriptionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITenantContext _tenantContext;

    public ResetSubscriptionBillingFlagsCommandHandler(
        IServiceSubscriptionRepository subscriptionRepository,
        IUnitOfWork unitOfWork,
        ITenantContext tenantContext)
    {
        _subscriptionRepository = subscriptionRepository;
        _unitOfWork = unitOfWork;
        _tenantContext = tenantContext;
    }

    public async Task<int> Handle(ResetSubscriptionBillingFlagsCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.CurrentTenantId
            ?? throw new InvalidOperationException("No tenant context available.");

        var termId = new AcademicTermId(request.AcademicTermId);

        StudentServiceId? serviceIdFilter = request.StudentServiceId.HasValue
            ? new StudentServiceId(request.StudentServiceId.Value)
            : null;

        var allSubscriptions = await _subscriptionRepository.GetAllByTermAsync(termId, tenantId, serviceIdFilter);

        var billedSubscriptions = allSubscriptions.Where(s => s.IsBilledForCurrentTerm).ToList();

        foreach (var subscription in billedSubscriptions)
        {
            subscription.ResetBillingForNewTerm();
            await _subscriptionRepository.UpdateAsync(subscription);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return billedSubscriptions.Count;
    }
}
