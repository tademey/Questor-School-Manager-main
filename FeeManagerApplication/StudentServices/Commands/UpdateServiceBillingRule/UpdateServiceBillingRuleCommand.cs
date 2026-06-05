using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.UpdateServiceBillingRule;

public record UpdateServiceBillingRuleCommand(
    Guid StudentServiceId,
    Guid BillingRuleId,
    string RuleName,
    BillingRuleType RuleType,
    string? ConditionKey,
    decimal? FixedPrice,
    decimal? DiscountPercentage,
    decimal? DiscountAmount,
    string? Description,
    int Priority,
    bool IsActive
) : IRequest;
