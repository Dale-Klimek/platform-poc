using Microsoft.EntityFrameworkCore;
using Platform.Domain.Common;
using Platform.Domain.Platform;
using Platform.Infrastructure.Persistence.Common;

namespace Platform.Infrastructure.Persistence.Core;

internal sealed class CoreContext(DbContextOptions<CoreContext> options) : BaseContext(options)
{
    public DbSet<AssetClass> AssetClasses => Set<AssetClass>();
    public DbSet<AssetGroup> AssetGroups => Set<AssetGroup>();
    public DbSet<AssetSector> AssetSectors => Set<AssetSector>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<Inbox> Inboxes => Set<Inbox>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("core");
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            entityType.SetTableName(entityType.DisplayName());
        }
        
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(CoreContext).Assembly,
            t => t.Namespace != null &&
                 t.Namespace.StartsWith($"{nameof(Platform)}.{nameof(Infrastructure)}.{nameof(Persistence)}.{nameof(Core)}"));
        modelBuilder.Ignore<DomainEventBase>();
        ApplyConfigurationToBaseAuditableEntity(modelBuilder);
    }
}   

