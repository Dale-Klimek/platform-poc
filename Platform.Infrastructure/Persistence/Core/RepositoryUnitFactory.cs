using Microsoft.Extensions.DependencyInjection;

namespace Platform.Infrastructure.Persistence.Core;


internal interface IRepositoryUnitFactory<TRepository>
    where TRepository : class
{
    ValueTask<IRepositoryUnit<TRepository>> CreateAsync(CancellationToken ct = default);
}

internal sealed class RepositoryUnitFactory<TRepository> : IRepositoryUnitFactory<TRepository>
    where TRepository : class
{
    private readonly IServiceScopeFactory _scopeFactory;
    public RepositoryUnitFactory(IServiceScopeFactory scopeFactory) => _scopeFactory = scopeFactory;

    public ValueTask<IRepositoryUnit<TRepository>> CreateAsync(CancellationToken ct = default)
    {
        var scope = _scopeFactory.CreateAsyncScope();
        var sp = scope.ServiceProvider;

        // These must be registered as Scoped
        var ctx  = sp.GetRequiredService<CoreContext>();
        var repo = sp.GetRequiredService<TRepository>();

        return ValueTask.FromResult<IRepositoryUnit<TRepository>>(
            new RepositoryUnit<TRepository>(scope, ctx, repo));
    }
}