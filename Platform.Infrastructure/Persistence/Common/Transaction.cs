using Microsoft.EntityFrameworkCore.Storage;
using Platform.Application.Common.Persistence;

namespace Platform.Infrastructure.Persistence.Common;

internal sealed class Transaction : ITransaction
{
    private readonly IDbContextTransaction _transaction;

    // ReSharper disable once ConvertToPrimaryConstructor
    public Transaction(IDbContextTransaction transaction)
    {
        _transaction = transaction ?? throw new ArgumentNullException(nameof(transaction));
    }

    public void Dispose() => _transaction.Dispose();
    

    public ValueTask DisposeAsync() => _transaction.DisposeAsync();

    public void Commit() => _transaction.Commit();

    public Task CommitAsync(CancellationToken cancellationToken = default) => _transaction.CommitAsync(cancellationToken);

    public void Rollback() => _transaction.Rollback();
    
    public Task RollbackAsync(CancellationToken cancellationToken = default) => _transaction.RollbackAsync(cancellationToken);

    public Task CreateSavePointAsync(string name, CancellationToken cancellationToken = default) =>
        _transaction.CreateSavepointAsync(name, cancellationToken);
    
    public Task RollbackToSavePointAsync(string name, CancellationToken cancellationToken = default) =>
        _transaction.RollbackToSavepointAsync(name, cancellationToken);
    
}