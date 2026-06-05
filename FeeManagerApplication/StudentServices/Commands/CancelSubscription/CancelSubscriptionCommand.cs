using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.CancelSubscription;

public record CancelSubscriptionCommand(Guid SubscriptionId, string? Reason = null) : IRequest;
