using FeeManagerDomain.Grades.Events;
using MediatR;

namespace FeeManagerApplication.Grades.EventHandlers
{
    public class GradeStatusChangedEventHandler : INotificationHandler<GradeStatusChangedEvent>
    {
        public Task Handle(GradeStatusChangedEvent notification, CancellationToken cancellationToken)
        {
            // Placeholder: extend to perform side effects when a grade's status changes.
            return Task.CompletedTask;
        }
    }
}
