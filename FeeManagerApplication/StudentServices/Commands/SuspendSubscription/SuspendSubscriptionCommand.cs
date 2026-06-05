using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.SuspendSubscription;

public record SuspendSubscriptionCommand(Guid SubscriptionId, string? Reason = null) : IRequest;
