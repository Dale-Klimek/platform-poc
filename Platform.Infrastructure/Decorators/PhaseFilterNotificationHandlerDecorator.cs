using System.Collections.Concurrent;
using Mediator;
using Platform.Application.Common.DomainEventHandlers;
using Platform.Domain.Common;

namespace Platform.Infrastructure.Decorators;

//Decorator: gates handler execution based on DomainEvent phase and handler marker interface
public sealed class PhaseFilterNotificationHandlerDecorator<T> : INotificationHandler<T>
    where T : INotification
{
    private static readonly ConcurrentDictionary<Type, (Type BeforeInterface, Type AfterInterface)> InterfaceCache = new();

    private readonly INotificationHandler<T> _inner;

    public PhaseFilterNotificationHandlerDecorator(INotificationHandler<T> inner) => _inner = inner;

    public ValueTask Handle(T notification, CancellationToken ct)
    {
        // Pass-through for non-domain events
        if (notification is not DomainEventBase domainEvent)
            return _inner.Handle(notification, ct);

        // Fast cancellation
        if (ct.IsCancellationRequested) return ValueTask.FromCanceled(ct);

        var msgType = notification.GetType();
        var innerType = _inner.GetType();

        // Cache the closed generic interface types to avoid repeated MakeGenericType allocations
        var (beforeInterface, afterInterface) = InterfaceCache.GetOrAdd(
            msgType,
            mt => (typeof(IBeforeCommitHandler<>).MakeGenericType(mt),
                typeof(IAfterCommitHandler<>).MakeGenericType(mt))
        );

        var isBefore = beforeInterface.IsAssignableFrom(innerType);
        var isAfter  = afterInterface.IsAssignableFrom(innerType);

        // Execute only when handler's marker matches the event phase
        if ((isBefore && domainEvent.Phase == Phase.Before) || (isAfter && domainEvent.Phase == Phase.After))
            return _inner.Handle(notification, ct);

        // Phase mismatch => no-op
        return ValueTask.CompletedTask;
    }
}