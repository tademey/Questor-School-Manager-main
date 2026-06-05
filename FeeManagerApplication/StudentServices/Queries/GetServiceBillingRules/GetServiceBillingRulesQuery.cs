using FeeManagerApplication.StudentServices.DTOs;
using MediatR;

namespace FeeManagerApplication.StudentServices.Queries.GetServiceBillingRules;

public record GetServiceBillingRulesQuery(Guid StudentServiceId) : IRequest<IReadOnlyList<ServiceBillingRuleDTO>>;
