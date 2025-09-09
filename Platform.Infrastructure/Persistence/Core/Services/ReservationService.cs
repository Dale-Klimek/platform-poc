using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Platform.Application.Common.Interfaces;
using Platform.Application.Common.Persistence;
using Platform.Domain.Common;
using Platform.Domain.Platform;

namespace Platform.Infrastructure.Persistence.Core.Services;
internal sealed class ReservationService<TEntity, TRepository> : IReservationService<TEntity, TRepository>
    where TEntity : BaseEntity
    where TRepository : class, IRepository<TEntity>
{
    private readonly IDbContextFactory<CoreContext> _contextFactory;
    private readonly IRepositoryUnitFactory<TRepository> _unitFactory;


    public ReservationService(IDbContextFactory<CoreContext> contextFactory, IRepositoryUnitFactory<TRepository> unitFactory)
    {
        _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        _unitFactory = unitFactory ?? throw new ArgumentNullException(nameof(unitFactory));
    }
    
    public async Task<TEntity> ValidateAndReserveAsync(
        Guid operationId,
        ApplyProbeAsync<TEntity, TRepository> applyProbe,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        var strategy = context.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(state: operationId, operation: async (opId, ct) => 
            await InternalValidateAndReserveAsync(operationId, applyProbe, ct), cancellationToken);
    }
    
    private async Task<TEntity> InternalValidateAndReserveAsync(
        Guid operationId,
        ApplyProbeAsync<TEntity, TRepository> applyProbe,
        CancellationToken ct = default)
    {
        await using var unit = await _unitFactory.CreateAsync(ct); // repo + ctx share the same scope
        var context = unit.Context;
        
        var result = await applyProbe(unit.Repository, ct);
        
        if (!context.ChangeTracker.HasChanges())
            throw new InvalidOperationException("applyProbe made no changes; check implementation.");
        
        var rowVersion = typeof(BaseCreatedAuditableEntity).IsAssignableFrom(typeof(TEntity)) ? context.Entry(result.Body).Property<byte[]?>("_rowVersion").CurrentValue : null;
        
        // Persist reservation (envelope)
        var envelope = new MessageEnvelope<TEntity>(
            operationId,
            typeof(TEntity).AssemblyQualifiedName!,
            result.Intent,
            1,
            result.Body,
            rowVersion is null ? null : Convert.ToBase64String(rowVersion));
        
        var reservation = Reservation.Create(operationId, envelope);
            
        await using var tx = await context.Database.BeginTransactionAsync(ct);
        
        try
        {
            await tx.CreateSavepointAsync("validate", ct);

            var changes = await context.SaveChangesAsync(ct);                 // exercises real constraints/triggers
            if(changes == 0)
                throw new InvalidOperationException("applyProbe failed to validate; check implementation.");
            await tx.RollbackToSavepointAsync("validate", ct);
            context.ChangeTracker.Clear();                      // avoid re-flushing probe changes
            
            context.Reservations.Add(reservation);
            
            try
            {
                await context.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (IsDuplicateKey(ex)) // protect post-commit retry
            {
                // Reservation already exists → treat as success (idempotent)
            }
            await tx.CommitAsync(ct);
        }
        catch
        {
            try { await tx.RollbackToSavepointAsync("validate", ct); }
            catch
            {
                // ignored
            }

            await tx.RollbackAsync(ct);
            throw;
        }
        return result.Body;
    }
    
    // Example dup-key helper for SQL Server (adjust if you're on another provider)
    private static bool IsDuplicateKey(DbUpdateException ex)
    {
        if (ex.InnerException is SqlException sql)
            return sql.Number is 2601 or 2627;
        return false;
    }
}