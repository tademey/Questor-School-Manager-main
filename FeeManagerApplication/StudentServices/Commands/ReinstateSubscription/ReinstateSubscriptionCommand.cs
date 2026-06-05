using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.ReinstateSubscription;

public record ReinstateSubscriptionCommand(Guid SubscriptionId) : IRequest;
