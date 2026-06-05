using FeeManagerDomain.StudentServices.Events;
using MediatR;

namespace FeeManagerApplication.StudentServices.EventHandlers;

public class ServiceSubscriptionCancelledEventHandler : INotificationHandler<ServiceSubscriptionTerminatedEvent>
{
    // Terminating a subscription leaves the bill intact.
    // The user may manually delete the bill from the student's fees page if desired.
    public Task Handle(ServiceSubscriptionTerminatedEvent notification, CancellationToken cancellationToken)
        => Task.CompletedTask;
}
