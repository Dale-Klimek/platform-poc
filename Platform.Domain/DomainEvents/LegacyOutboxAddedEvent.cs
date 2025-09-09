using Mediator;
using Platform.Domain.Common;

namespace Platform.Domain.DomainEvents;

public sealed record LegacyOutboxAddedEvent (Guid OperationId) : DomainEventBase, INotification;