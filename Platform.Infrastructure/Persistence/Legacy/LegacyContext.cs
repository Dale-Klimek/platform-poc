using Microsoft.EntityFrameworkCore;
using Platform.Application.Common.Persistence;
using Platform.Domain.Common;
using Platform.Domain.Legacy;
using Platform.Infrastructure.Persistence.Common;

namespace Platform.Infrastructure.Persistence.Legacy;

internal sealed class LegacyContext(DbContextOptions<LegacyContext> options) : BaseContext(options), ILegacyUnitOfWork
{
    public DbSet<LegacyOutbox> LegacyOutboxes => Set<LegacyOutbox>();
    public DbSet<AssetClass> AssetClasses => Set<AssetClass>();
    public DbSet<AssetType> AssetTypes => Set<AssetType>();
    
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("dt");
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            entityType.SetTableName(entityType.DisplayName());
        }
        
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(LegacyContext).Assembly,
            t => t.Namespace != null &&
                 t.Namespace.StartsWith($"{nameof(Platform)}.{nameof(Infrastructure)}.{nameof(Persistence)}.{nameof(Legacy)}"));
        modelBuilder.Ignore<DomainEventBase>();
        ApplyConfigurationToBaseAuditableEntity(modelBuilder);
    }


    public Task<int> SaveChangesAsync(Guid operationId, CancellationToken ct = default)
    {
        if (Guid.Empty == operationId)
            throw new ArgumentException("operationId is required.", nameof(operationId));
        
        var pending = ChangeTracker
            .Entries<BaseEntity>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Select(e => new
            {
                Entry = e,
                Intent = e.State switch
                {
                    EntityState.Added    => Intent.Create,
                    EntityState.Modified => Intent.Update,
                    EntityState.Deleted  => Intent.Delete,
                    _                    => throw new InvalidOperationException("Unexpected state")
                },
                TypeName = e.Metadata?.ClrType?.FullName ?? e.Entity.GetType().FullName!
            })
            .ToList(); 
        
        var outboxes = new List<LegacyOutbox>(pending.Count);
        foreach (var x in pending)
        {
            var entity = x.Entry.Entity;
            //x.Entry.Entity.
            var rowVersion = entity is BaseCreatedAuditableEntity ? Entry(entity).Property<byte[]?>("_rowVersion").CurrentValue : null;
            var envelope = new MessageEnvelope<BaseEntity>(
                operationId,
                x.TypeName,
                x.Intent,
                SchemaVersion: 1,
                Body: x.Entry.Entity,
                RowVersionBase64: rowVersion is null ? null : Convert.ToBase64String(rowVersion),
                CorrelationId: null,
                CausationId: null
            );

            outboxes.Add(new LegacyOutbox(operationId, envelope));
        }
        
        LegacyOutboxes.AddRange(outboxes);
        
        return SaveChangesAsync(ct);
    }
}
