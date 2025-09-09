using System.Text.Json;
using Platform.Domain.Common;
using Platform.Domain.DomainEvents;
using Platform.Domain.Extensions;

namespace Platform.Domain.Platform;

public sealed class Reservation : BaseEntity
{
    public Guid OperationId { get; private set; }
    public string PayloadJson { get; private set; } = null!;
    public byte[] HashOfIntent { get; private set; } = [];
    public DateTimeOffset ReservedAtUtc { get; private set; }
    public DateTimeOffset ExpiresAtUtc { get; private set; }

    private Reservation(Guid operationId, string jsonPayload)
    {
        OperationId = operationId;
        PayloadJson = jsonPayload;
        HashOfIntent = jsonPayload.CalculateSha256Hash();
        ReservedAtUtc = DateTimeOffset.UtcNow;
        ExpiresAtUtc = DateTimeOffset.UtcNow.AddHours(1);
    }

    public static Reservation Create<T>(Guid operationId, MessageEnvelope<T> entity) where T : BaseEntity
    {
        var jsonPayload = JsonSerializer.Serialize(entity, DomainUtility.SerializerOptions);
        return new Reservation(operationId, jsonPayload);
    }
    
    
    private Reservation()
    {
        // EF Core
    }
}

