using FeeManagerApplication.StudentServices.DTOs;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.StudentServices;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.StudentServices.Queries.GetSubscriptionsForTerm;

public class GetSubscriptionsForTermQueryHandler : IRequestHandler<GetSubscriptionsForTermQuery, IReadOnlyList<ServiceSubscriptionDTO>>
{
    private readonly IServiceSubscriptionRepository _subscriptionRepository;
    private readonly IAcademicPeriodRepository _academicPeriodRepository;
    private readonly ITenantContext _tenantContext;

    public GetSubscriptionsForTermQueryHandler(
        IServiceSubscriptionRepository subscriptionRepository,
        IAcademicPeriodRepository academicPeriodRepository,
        ITenantContext tenantContext)
    {
        _subscriptionRepository = subscriptionRepository;
        _academicPeriodRepository = academicPeriodRepository;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<ServiceSubscriptionDTO>> Handle(GetSubscriptionsForTermQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.CurrentTenantId
            ?? throw new InvalidOperationException("No tenant context available.");

        var termId = new AcademicTermId(request.AcademicTermId);
        StudentServiceId? serviceIdFilter = request.StudentServiceId.HasValue
            ? new StudentServiceId(request.StudentServiceId.Value)
            : null;

        var subscriptions = await _subscriptionRepository.GetAllByTermAsync(termId, tenantId, serviceIdFilter);

        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<SubscriptionStatus>(request.Status, ignoreCase: true, out var statusFilter))
        {
            subscriptions = subscriptions.Where(s => s.Status == statusFilter).ToList();
        }

        var terms = await _academicPeriodRepository.GetAllTermsAsync();
        var termLookup = terms.ToDictionary(t => (Guid)t.Id, t => string.IsNullOrWhiteSpace(t.TermFullName) ? t.TermName : t.TermFullName);
        return subscriptions.Select(s => MapToDTO(s, termLookup)).ToList().AsReadOnly();
    }

    private static ServiceSubscriptionDTO MapToDTO(ServiceSubscription s, Dictionary<Guid, string> termLookup)
    {
        var studentName = s.Student?.Name != null
            ? $"{s.Student.Name.LastName} {s.Student.Name.FirstName}"
            : string.Empty;

        var studentNumber = s.Student?.StudentNumber.Value ?? string.Empty;
        var serviceName = s.StudentService?.Name ?? string.Empty;
        var serviceCategory = s.StudentService?.Category.ToString() ?? string.Empty;
        var effectivePrice = s.StudentService != null
            ? s.GetEffectivePrice(s.StudentService.BasePrice, s.StudentService.BillingRules)
            : s.CustomPrice ?? 0;
        var termName = termLookup.TryGetValue(s.AcademicTermId, out var tn) ? tn : string.Empty;

        return new ServiceSubscriptionDTO(
            s.Id, s.TenantId, s.StudentId, studentName, studentNumber,
            s.StudentServiceId, serviceName, serviceCategory,
            s.AcademicTermId, termName, s.Status.ToString(), s.StartDate, s.EndDate,
            s.ConditionKey, s.SubscriptionLabel, s.CustomPrice, effectivePrice,
            s.SuspensionReason, s.SuspendedDate, s.IsBilledForCurrentTerm,
            s.LastBilledDate, s.SubscribedBy, s.CreatedDate);
    }
}
