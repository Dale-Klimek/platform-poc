using Microsoft.Extensions.DependencyInjection;

namespace Platform.Infrastructure.Persistence.Core;

internal interface IRepositoryUnit<out TRepository> : IAsyncDisposable
    where TRepository : class
{
    CoreContext Context { get; }
    TRepository Repository { get; }
}

internal sealed class RepositoryUnit<TRepository> : IRepositoryUnit<TRepository>
    where TRepository : class
{
    private readonly AsyncServiceScope _scope;
    public RepositoryUnit(AsyncServiceScope scope, CoreContext ctx, TRepository repo)
        => (_scope, Context, Repository) = (scope, ctx, repo);

    public CoreContext Context { get; }
    public TRepository Repository { get; }

    public ValueTask DisposeAsync() => _scope.DisposeAsync();
}