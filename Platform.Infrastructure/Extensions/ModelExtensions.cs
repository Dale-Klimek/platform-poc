using Newtonsoft.Json;
using Platform.Domain.Common;
using Platform.Domain.Platform;
using Platform.Infrastructure.ContractResolver;
using Platform.Infrastructure.Persistence.Core;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Platform.Infrastructure.Extensions;

internal static class MessageEnvelopeExtensions
{
    private static JsonSerializerSettings GetSerializerSettings { get; } = new()
    {
        // Let Newtonsoft call private parameterless constructors
        ConstructorHandling = ConstructorHandling.AllowNonPublicDefaultConstructor,
        ContractResolver = new PrivateSetterContractResolver()
    };
    
    // come back and add performance enhancements such as source generation
    internal static MessageEnvelope<TBase> DeserializeEnvelopeAs<TBase>(this Reservation reservation,
        CoreContext context) where TBase : BaseEntity
    {
        
        // 1) Strongly-typed first pass (no JsonDocument / GetProperty)
        var opaque = JsonSerializer.Deserialize<MessageEnvelopeOpaque>(reservation.PayloadJson, Domain.DomainUtility.SerializerOptions)
                     ?? throw new InvalidOperationException("Invalid envelope JSON.");
        
        
        // 2) Resolve target CLR type: AQN first, then EF model
        var targetType =
            Type.GetType(opaque.EntityType, throwOnError: false)
            ?? context.Model.GetEntityTypes()
                .FirstOrDefault(et =>
                    et.ClrType.FullName == opaque.EntityType ||
                    et.ClrType.Name     == opaque.EntityType)
                ?.ClrType
            ?? throw new InvalidOperationException($"Unknown entity type '{opaque.EntityType}'.");
        
        
        // 3) Guardrails
        if (!typeof(TBase).IsAssignableFrom(targetType))
            throw new InvalidOperationException(
                $"Resolved type '{targetType.FullName}' is not assignable to {typeof(TBase).FullName}.");
        
        if (context.Model.FindEntityType(targetType) is null)
            throw new InvalidOperationException($"Type '{targetType.FullName}' is not mapped in the EF model.");
        
        
        var body = JsonConvert.DeserializeObject( opaque.Body.GetRawText(), targetType, GetSerializerSettings) as TBase;
        if(body is null)
            throw new InvalidOperationException("Invalid body JSON.");
        
        // 5) Return a strongly-typed envelope over your base/interface
        return new MessageEnvelope<TBase>(
            opaque.OperationId,
            opaque.EntityType,
            opaque.Intent,
            opaque.SchemaVersion,
            body,
            opaque.RowVersionBase64,
            opaque.CorrelationId,
            opaque.CausationId
        );
    }
}
