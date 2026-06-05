using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.UpdateSubscriptionConditionKey;

public record UpdateSubscriptionConditionKeyCommand(
    Guid SubscriptionId,
    string? ConditionKey,
    string? SubscriptionLabel = null
) : IRequest;
