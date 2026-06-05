using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.DeleteServiceBillingRule;

public record DeleteServiceBillingRuleCommand(Guid StudentServiceId, Guid BillingRuleId) : IRequest;
