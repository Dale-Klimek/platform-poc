namespace Platform.Application.Common.Persistence;

public interface ITransaction : IDisposable, IAsyncDisposable
{
    void Commit();
    Task CommitAsync(CancellationToken cancellationToken = default);
    void Rollback();
    Task RollbackAsync(CancellationToken cancellationToken = default);
    Task CreateSavePointAsync(string name, CancellationToken cancellationToken = default);
    Task RollbackToSavePointAsync(string name, CancellationToken cancellationToken = default);
}
