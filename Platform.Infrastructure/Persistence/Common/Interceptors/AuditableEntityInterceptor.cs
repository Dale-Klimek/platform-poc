using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Platform.Domain.Common;
using Platform.Domain.Extensions;
using Platform.Domain.Interfaces;

namespace Platform.Infrastructure.Persistence.Common.Interceptors;

internal sealed class AuditableEntityInterceptor : SaveChangesInterceptor
{
    private readonly TimeProvider _timeProvider;
    private readonly IUser _user;

    // ReSharper disable once ConvertToPrimaryConstructor
    public AuditableEntityInterceptor(TimeProvider timeProvider, IUser user)
    {
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
        _user = user ?? throw new ArgumentNullException(nameof(user));
    }
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        UpdateEntities(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData,
        InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        UpdateEntities(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }
    
    private void UpdateEntities(DbContext? context)
    {
        if(context is null)
            return;
        foreach (var entry in context.ChangeTracker.Entries<BaseCreatedAuditableEntity>())
        {
            if (entry.State is not (EntityState.Added or EntityState.Modified) &&
                !HasChangedOwnedEntities(entry)) continue;
            var utcNow = _timeProvider.GetUtcNow();
            if (entry.State == EntityState.Added)
            {
                entry.Entity.SetCreatedBy(_user.UserName);
                entry.Entity.SetDateCreated(utcNow);
            }

            if (entry.Entity is not BaseUpdatedAuditableEntity auditableEntity) continue;
            auditableEntity.SetUpdatedBy(_user.UserName);
            auditableEntity.SetDateUpdated(utcNow);
        }
    }

    private static bool HasChangedOwnedEntities(EntityEntry entry) =>
        entry.References.Any(r =>
            r.TargetEntry is not null && r.TargetEntry.Metadata.IsOwned() &&
            (r.TargetEntry.State is EntityState.Added or EntityState.Modified));
}