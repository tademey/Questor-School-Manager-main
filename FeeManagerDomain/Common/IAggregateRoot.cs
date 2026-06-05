using FeeManagerDomain.Common.Events;

namespace FeeManagerDomain.Common
{
    /// <summary>
    /// Marks a class as a DDD aggregate root.
    /// Aggregate roots collect domain events internally; the infrastructure layer
    /// dispatches them after SaveChangesAsync() via MediatR IPublisher.
    /// </summary>
    public interface IAggregateRoot
    {
        /// <summary>
        /// Domain events raised by this aggregate since it was last saved.
        /// </summary>
        IReadOnlyCollection<IDomainEvent> DomainEvents { get; }

        /// <summary>
        /// Called by the DbContext after events are dispatched to clear the queue.
        /// Do not call this manually from application code.
        /// </summary>
        void ClearDomainEvents();
    }
}
