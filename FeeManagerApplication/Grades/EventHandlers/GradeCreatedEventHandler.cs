using FeeManagerDomain.Grades.Events;
using MediatR;

namespace FeeManagerApplication.Grades.EventHandlers
{
    public class GradeCreatedEventHandler : INotificationHandler<GradeCreatedEvent>
    {
        public Task Handle(GradeCreatedEvent notification, CancellationToken cancellationToken)
        {
            // Placeholder: extend to perform side effects when a grade is created.
            return Task.CompletedTask;
        }
    }
}
