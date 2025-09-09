using Platform.Application.Common.Persistence;
using Platform.Domain.Common;

namespace Platform.Application.Common.Interfaces;

public delegate Task<(Intent Intent, TEntity Body)> ApplyProbeAsync<TEntity, in TRepository>(
    TRepository repo, CancellationToken ct) 
    where TEntity : BaseEntity 
    where TRepository : IRepository<TEntity>;

public interface IReservationService<TEntity, out TRepository> 
    where TEntity: BaseEntity 
    where TRepository : IRepository<TEntity>
{
    Task<TEntity> ValidateAndReserveAsync(
        Guid operationId,
        ApplyProbeAsync<TEntity, TRepository> applyProbe,
        CancellationToken cancellationToken = default);
}
