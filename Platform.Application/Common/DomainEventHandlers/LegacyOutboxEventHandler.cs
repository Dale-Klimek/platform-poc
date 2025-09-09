using Platform.Application.Common.Interfaces;
using Platform.Domain.DomainEvents;

namespace Platform.Application.Common.DomainEventHandlers;

public class LegacyOutboxEventHandler : IAfterCommitHandler<LegacyOutboxAddedEvent>
{
    private readonly IOutboxNotifier _outboxNotifier;

    public LegacyOutboxEventHandler(IOutboxNotifier outboxNotifier)
    {
        _outboxNotifier = outboxNotifier ?? throw new ArgumentNullException(nameof(outboxNotifier));
    }
    
    public ValueTask Handle(LegacyOutboxAddedEvent notification, CancellationToken cancellationToken)
    {
        _outboxNotifier.Notify();
        return ValueTask.CompletedTask;
    }
}