using System.Runtime.CompilerServices;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Platform.Domain.Common;

namespace Platform.Infrastructure.Persistence.Common.Interceptors;

public sealed class DispatchDomainEventsInterceptor : SaveChangesInterceptor
{
    
    private sealed class PendingEvents { public List<DomainEventBase> Events { get; } = new(); }

    private static readonly ConditionalWeakTable<DbContext, PendingEvents> Pending = new();
    private readonly IMediator _mediator;
    
    public DispatchDomainEventsInterceptor(IMediator mediator) => _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData data, InterceptionResult<int> result, CancellationToken ct = default)
    {
        var ctx = data.Context;
        if (ctx is null) return await base.SavingChangesAsync(data, result, ct);
        
        // 1) Collect & clear ONCE before save
        var events = GetDomainEvents(ctx, clear: true);
        
        if (events.Count <= 0) return await base.SavingChangesAsync(data, result, ct);
        
        // Stash with the DbContext lifetime (no leaks)
        var pending = Pending.GetOrCreateValue(ctx);
        pending.Events.AddRange(events);

        // 2) Publish BEFORE
        foreach (var e in events)
            await _mediator.Publish(e with { Phase = Phase.Before }, ct);
        // stash for after
        //ctx.Items()["__pendingEvents"] = events;
        return await base.SavingChangesAsync(data, result, ct);
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData data, int result, CancellationToken ct = default)
    {
        var ctx = data.Context;
        if (ctx is null ||
            !Pending.TryGetValue(ctx, out var pending) ||
            pending.Events.Count <= 0) return await base.SavedChangesAsync(data, result, ct); // only on success
        
        // 3) Publish AFTER for the SAME set captured before save
        foreach (var e in pending.Events)
            await _mediator.Publish(e with { Phase = Phase.After }, ct);

        // 4) Cleanup
        Pending.Remove(ctx);
        return await base.SavedChangesAsync(data, result, ct);
    }
    
    public override Task SaveChangesFailedAsync(
        DbContextErrorEventData eventData,
        CancellationToken ct = default)
    {
        var ctx = eventData.Context;
        if (ctx is not null && Pending.TryGetValue(ctx, out _))
        {
            // On failure, do NOT publish After; just cleanup
            Pending.Remove(ctx);
        }

        return base.SaveChangesFailedAsync(eventData, ct);
    }
    
    private static List<DomainEventBase> GetDomainEvents(DbContext? context, bool clear = true)
     {
         if(context is null)
             return [];

         var entities = context.ChangeTracker.Entries<BaseEntity>()
             .Where(x => x.Entity.DomainEvents.Any())
             .Select(x => x.Entity)
             .ToList();

         var domainEvents = entities.SelectMany(x => x.DomainEvents).ToList();
         
         if(clear)
            entities.ForEach(e => e.ClearDomainEvents());
         
         return domainEvents;
     }
}