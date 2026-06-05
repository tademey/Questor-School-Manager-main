using FeeManagerApplication.StudentServices.DTOs;
using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Queries.GetServiceBillingRules;

public class GetServiceBillingRulesQueryHandler : IRequestHandler<GetServiceBillingRulesQuery, IReadOnlyList<ServiceBillingRuleDTO>>
{
    private readonly IStudentServiceRepository _serviceRepository;

    public GetServiceBillingRulesQueryHandler(IStudentServiceRepository serviceRepository)
        => _serviceRepository = serviceRepository;

    public async Task<IReadOnlyList<ServiceBillingRuleDTO>> Handle(GetServiceBillingRulesQuery request, CancellationToken cancellationToken)
    {
        var service = await _serviceRepository.GetByIdAsync(new StudentServiceId(request.StudentServiceId));
        if (service == null)
            return Array.Empty<ServiceBillingRuleDTO>();

        return service.BillingRules
            .Select(r => new ServiceBillingRuleDTO(
                Id: r.Id.Value,
                StudentServiceId: service.Id.Value,
                RuleName: r.RuleName,
                RuleDescription: r.RuleDescription,
                RuleType: r.RuleType.ToString(),
                FixedPrice: r.FixedPrice,
                DiscountPercentage: r.DiscountPercentage,
                DiscountAmount: r.DiscountAmount,
                ConditionKey: r.ConditionKey,
                Priority: r.Priority,
                IsActive: r.IsActive,
                CreatedDate: r.CreatedDate))
            .ToList()
            .AsReadOnly();
    }
}
