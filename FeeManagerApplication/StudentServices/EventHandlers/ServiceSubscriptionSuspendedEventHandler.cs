using FeeManagerDomain.StudentServices.Events;
using MediatR;

namespace FeeManagerApplication.StudentServices.EventHandlers;

public class ServiceSubscriptionSuspendedEventHandler : INotificationHandler<ServiceSubscriptionSuspendedEvent>
{
    // Suspending a subscription leaves the bill intact.
    // The user may manually delete the bill from the student's fees page if desired.
    public Task Handle(ServiceSubscriptionSuspendedEvent notification, CancellationToken cancellationToken)
        => Task.CompletedTask;
}
