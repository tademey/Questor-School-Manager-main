using FeeManagerApplication.StudentServices.DTOs;
using FeeManagerApplication.StudentServices.Queries.GetStudentSubscriptions;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Queries.GetSubscriptionById;

public class GetSubscriptionByIdQueryHandler : IRequestHandler<GetSubscriptionByIdQuery, ServiceSubscriptionDTO?>
{
    private readonly IServiceSubscriptionRepository _subscriptionRepository;
    private readonly IAcademicPeriodRepository _academicPeriodRepository;

    public GetSubscriptionByIdQueryHandler(
        IServiceSubscriptionRepository subscriptionRepository,
        IAcademicPeriodRepository academicPeriodRepository)
    {
        _subscriptionRepository = subscriptionRepository;
        _academicPeriodRepository = academicPeriodRepository;
    }

    public async Task<ServiceSubscriptionDTO?> Handle(GetSubscriptionByIdQuery request, CancellationToken cancellationToken)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(new ServiceSubscriptionId(request.SubscriptionId));
        if (subscription == null) return null;

        var studentName = subscription.Student?.Name != null
            ? $"{subscription.Student.Name.LastName} {subscription.Student.Name.FirstName}"
            : string.Empty;

        var studentNumber = subscription.Student?.StudentNumber.Value ?? string.Empty;
        var serviceName = subscription.StudentService?.Name ?? string.Empty;
        var serviceCategory = subscription.StudentService?.Category.ToString() ?? string.Empty;
        var effectivePrice = subscription.StudentService != null
            ? subscription.GetEffectivePrice(subscription.StudentService.BasePrice, subscription.StudentService.BillingRules)
            : subscription.CustomPrice ?? 0;

        var terms = await _academicPeriodRepository.GetAllTermsAsync();
        var termName = terms.FirstOrDefault(t => (Guid)t.Id == (Guid)subscription.AcademicTermId) is { } term
            ? (string.IsNullOrWhiteSpace(term.TermFullName) ? term.TermName : term.TermFullName)
            : string.Empty;

        return new ServiceSubscriptionDTO(
            subscription.Id, subscription.TenantId, subscription.StudentId, studentName, studentNumber,
            subscription.StudentServiceId, serviceName, serviceCategory,
            subscription.AcademicTermId, termName, subscription.Status.ToString(), subscription.StartDate, subscription.EndDate,
            subscription.ConditionKey, subscription.SubscriptionLabel, subscription.CustomPrice, effectivePrice,
            subscription.SuspensionReason, subscription.SuspendedDate, subscription.IsBilledForCurrentTerm,
            subscription.LastBilledDate, subscription.SubscribedBy, subscription.CreatedDate);
    }
}
