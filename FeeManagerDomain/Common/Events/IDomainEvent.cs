using System;

namespace FeeManagerDomain.Common.Events
{
    /// <summary>
    /// Base interface for all domain events.
    /// Domain events represent something that happened in the domain that domain experts care about.
    /// </summary>
    public interface IDomainEvent
    {
        /// <summary>
        /// Unique identifier for this event instance.
        /// </summary>
        Guid EventId { get; }
        
        /// <summary>
        /// When the event occurred.
        /// </summary>
        DateTime OccurredOn { get; }
        
        /// <summary>
        /// Version of the event for handling schema changes.
        /// </summary>
        int Version { get; }
    }

    /// <summary>
    /// Base class for domain events providing common functionality.
    /// </summary>
    public abstract class DomainEvent : IDomainEvent
    {
        protected DomainEvent()
        {
            EventId = Guid.NewGuid();
            OccurredOn = DateTime.UtcNow;
            Version = 1;
        }

        public Guid EventId { get; }
        public DateTime OccurredOn { get; }
        public virtual int Version { get; } = 1;
    }
}
