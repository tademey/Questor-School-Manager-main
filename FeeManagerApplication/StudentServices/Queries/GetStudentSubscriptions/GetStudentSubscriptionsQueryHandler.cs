using FeeManagerApplication.StudentServices.DTOs;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.StudentServices;
using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.StudentServices.Queries.GetStudentSubscriptions;

public class GetStudentSubscriptionsQueryHandler : IRequestHandler<GetStudentSubscriptionsQuery, IReadOnlyList<ServiceSubscriptionDTO>>
{
    private readonly IServiceSubscriptionRepository _subscriptionRepository;
    private readonly IAcademicPeriodRepository _academicPeriodRepository;

    public GetStudentSubscriptionsQueryHandler(
        IServiceSubscriptionRepository subscriptionRepository,
        IAcademicPeriodRepository academicPeriodRepository)
    {
        _subscriptionRepository = subscriptionRepository;
        _academicPeriodRepository = academicPeriodRepository;
    }

    public async Task<IReadOnlyList<ServiceSubscriptionDTO>> Handle(GetStudentSubscriptionsQuery request, CancellationToken cancellationToken)
    {
        var subscriptions = await _subscriptionRepository.GetActiveByStudentAndTermAsync(
            new StudentId(request.StudentId), new AcademicTermId(request.AcademicTermId));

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
