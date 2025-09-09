namespace Platform.Application.Common.Persistence;

public interface ILegacyUnitOfWork
{
    //Task<int> SaveChangesAsync(CancellationToken ct = default);                 // optional keep
    Task<int> SaveChangesAsync(Guid operationId, CancellationToken ct = default);
    Task<ITransaction> BeginTransactionAsync(CancellationToken ct = default);
}