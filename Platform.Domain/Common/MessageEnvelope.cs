using System.Text.Json;
using Platform.Domain.Platform;

namespace Platform.Domain.Common;

public enum Intent { Create, Update, Delete }

// Common header surface (non-generic)
public interface IMessageEnvelope
{
    Guid OperationId { get; }
    string EntityType { get; }
    Intent Intent { get; }
    int SchemaVersion { get; }
    string? RowVersionBase64 { get; }
    Guid? CorrelationId { get; }
    Guid? CausationId { get; }
    
}

// First-pass: typed, non-generic envelope with an opaque Body
public sealed record MessageEnvelopeOpaque(
    Guid OperationId,
    string EntityType,
    Intent Intent,
    int SchemaVersion,
    JsonElement Body,
    string? RowVersionBase64,
    Guid? CorrelationId = null,
    Guid? CausationId = null
    
) : IMessageEnvelope;

public record MessageEnvelope<T>(
    Guid OperationId,
    string EntityType,          // e.g. "Order"
    Intent Intent,
    int SchemaVersion,          // bump when payload shape changes
    T Body,
    string? RowVersionBase64, // Single shadow concurrency token: base64 rowversion 
    Guid? CorrelationId = null, // optional tracing
    Guid? CausationId = null
) : IMessageEnvelope where T : BaseEntity;
