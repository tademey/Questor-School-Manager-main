using FeeManagerDomain.Common;
using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.CreateServiceBillingRule;

public class CreateServiceBillingRuleCommandHandler : IRequestHandler<CreateServiceBillingRuleCommand, Guid>
{
    private readonly IStudentServiceRepository _serviceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateServiceBillingRuleCommandHandler(
        IStudentServiceRepository serviceRepository,
        IUnitOfWork unitOfWork)
    {
        _serviceRepository = serviceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateServiceBillingRuleCommand request, CancellationToken cancellationToken)
    {
        var service = await _serviceRepository.GetByIdAsync(new StudentServiceId(request.StudentServiceId))
            ?? throw new InvalidOperationException($"Student service {request.StudentServiceId} not found.");

        ServiceBillingRule rule;
        if (request.FixedPrice.HasValue)
        {
            rule = ServiceBillingRule.CreateFixedPriceRule(
                service.TenantId,
                service.Id,
                request.RuleType,
                request.RuleName,
                request.FixedPrice.Value,
                request.ConditionKey,
                request.Description,
                request.Priority);
        }
        else
        {
            rule = ServiceBillingRule.CreateDiscountRule(
                service.TenantId,
                service.Id,
                request.RuleType,
                request.RuleName,
                request.DiscountPercentage,
                request.DiscountAmount,
                request.ConditionKey,
                request.Description,
                request.Priority);
        }

        service.AddBillingRule(rule);
        await _serviceRepository.UpdateAsync(service);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return rule.Id.Value;
    }
}
