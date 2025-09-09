using Mediator;

namespace Platform.Domain.Common;

// not a fan of this phase enum, but it's a start
// come back and revisit
public enum Phase { None, Before, After }
public abstract record DomainEventBase : INotification
{
    public DateTime DateOccured { get; protected set; } = DateTime.UtcNow;
    public Phase Phase { get; init; } = Phase.None; // default
}