using Microsoft.EntityFrameworkCore;
using Platform.Application.Common.Interfaces;
using Platform.Domain.Common;
using Platform.Domain.Platform;
using Platform.Infrastructure.Extensions;

namespace Platform.Infrastructure.Persistence.Core.Services;
internal sealed class FinalizeReservationService : IFinalizeReservationService
{
    private readonly IDbContextFactory<CoreContext> _contextFactory;

    public FinalizeReservationService(IDbContextFactory<CoreContext> contextFactory)
    {
        _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
    }   
    
    public async Task FinalizeReservation(Guid operationId, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        
        var strategy = context.Database.CreateExecutionStrategy();

        await strategy.ExecuteAsync(async () =>
        {
            await FinalizeReservationInternal(operationId, cancellationToken);
        });
    }

    private async Task FinalizeReservationInternal(Guid operationId, CancellationToken ct)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        await using var tx = await context.Database.BeginTransactionAsync(ct);
        // idempotency check (optional—Inbox PK also guards)
        if (await context.Inboxes.AnyAsync(i => i.OperationId == operationId, ct))
        {
            await tx.CommitAsync(ct);
            return;
        }
        
        // Lock & load reservation (serialize contenders)
        var reservation = await context.Reservations
            .FromSqlRaw("SELECT * FROM core.Reservation WITH (UPDLOCK, HOLDLOCK) WHERE OperationId = {0}", operationId)
            .AsTracking()
            .FirstOrDefaultAsync(ct);
        
        if (reservation is null)
            return;
    
        var messageEntity = reservation.DeserializeEnvelopeAs<BaseEntity>(context);
        var entity = messageEntity.Body;
        switch (messageEntity.Intent)
        {
            case Intent.Create:
                context.Add(entity);
                break;
            case Intent.Update:
                context.Attach(entity);
                context.Entry(entity).State = EntityState.Modified;
                if (entity is BaseCreatedAuditableEntity && messageEntity.RowVersionBase64 is not null)
                    context.Entry(entity).Property("_rowVersion").OriginalValue =
                        Convert.FromBase64String(messageEntity.RowVersionBase64);
                break;
            case Intent.Delete:
                
                context.Attach(entity);
                context.Entry(entity).State = EntityState.Deleted; // or soft-delete logic here;
                if (entity is BaseCreatedAuditableEntity && messageEntity.RowVersionBase64 is not null)
                    context.Entry(entity).Property("_rowVersion").OriginalValue =
                        Convert.FromBase64String(messageEntity.RowVersionBase64);
                break;
            default:
                throw new InvalidOperationException("Invalid intent.");
        }
        
        context.Inboxes.Add(new Inbox { OperationId = operationId, AppliedAt = DateTime.UtcNow });
        context.Remove(reservation);
        
        try
        {
            await context.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            foreach (var e in ex.Entries)
            {
                var db = await e.GetDatabaseValuesAsync(ct); // loads current values (incl. token)
                if (db is null) throw; // row deleted
                e.OriginalValues.SetValues(db); // align originals to DB (store wins)
            }

            await context.SaveChangesAsync(ct); // retry applies queued changes
        }

        await tx.CommitAsync(ct);
    }
}