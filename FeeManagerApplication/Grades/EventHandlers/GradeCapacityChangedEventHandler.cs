using FeeManagerDomain.Grades.Events;
using MediatR;

namespace FeeManagerApplication.Grades.EventHandlers
{
    public class GradeCapacityChangedEventHandler : INotificationHandler<GradeCapacityChangedEvent>
    {
        public Task Handle(GradeCapacityChangedEvent notification, CancellationToken cancellationToken)
        {
            // Placeholder: extend to perform side effects when a grade's capacity changes.
            return Task.CompletedTask;
        }
    }
}
