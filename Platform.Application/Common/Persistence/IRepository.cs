using Platform.Domain.Common;

namespace Platform.Application.Common.Persistence;

public interface IRepository<T> where T : BaseEntity
{
    // void Add(T entity);
    // void Remove(T entity);
    IUnitOfWork UnitOfWork { get; }
}