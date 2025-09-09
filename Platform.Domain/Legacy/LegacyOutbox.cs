using System.Text.Json;
using Platform.Domain.Common;
using Platform.Domain.DomainEvents;
using Platform.Domain.Extensions;

namespace Platform.Domain.Legacy;
public enum OutboxStatus
{
    PendingNew,   // waiting to apply to NEW
    Processing,   // claimed by a worker
    Sent,         // successfully applied to NEW
    Dead          // terminal failure; needs ops action
}
public sealed class LegacyOutbox : BaseEntity
{
    public long LegacyOutboxId { get; private set; }
    public Guid OperationId { get; private set; }
    public string JsonPayload { get; private set; }
    public byte[] HashOfIntent { get; private set; }
    public OutboxStatus Status { get; private set; }
    public int AttemptCount { get; private set; }
    public DateTimeOffset VisibilityUtc { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public string? ErrorMessage { get; private set; }

    public LegacyOutbox(Guid operationId, MessageEnvelope<BaseEntity> entity)
    {
        var jsonPayload = JsonSerializer.Serialize(entity, DomainUtility.SerializerOptions);
        OperationId = operationId;
        JsonPayload = jsonPayload;
        Status = OutboxStatus.PendingNew;
        AttemptCount = 0;
        VisibilityUtc = DateTimeOffset.UtcNow;
        CreatedAtUtc = DateTimeOffset.UtcNow;
        ErrorMessage = null;
        HashOfIntent = jsonPayload.CalculateSha256Hash();
        AddDomainEvent(new LegacyOutboxAddedEvent(operationId));
    }
    
    private LegacyOutbox()
    {
        // EF Core
    }
}