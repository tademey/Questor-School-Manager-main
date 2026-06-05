using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.CreateServiceBillingRule;

public record CreateServiceBillingRuleCommand(
    Guid StudentServiceId,
    string RuleName,
    BillingRuleType RuleType,
    string? ConditionKey,
    decimal? FixedPrice,
    decimal? DiscountPercentage,
    decimal? DiscountAmount,
    string? Description,
    int Priority = 100
) : IRequest<Guid>;
