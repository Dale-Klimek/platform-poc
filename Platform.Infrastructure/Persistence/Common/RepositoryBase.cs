using Microsoft.EntityFrameworkCore;
using Platform.Application.Common.Persistence;

namespace Platform.Infrastructure.Persistence.Common;


internal abstract class RepositoryBase<TContext, TEntity> where TEntity : class where TContext : DbContext, IUnitOfWork
{
    protected TContext Context { get; }
    protected DbSet<TEntity> Set => Context.Set<TEntity>();
    public IUnitOfWork UnitOfWork => Context;
    
    protected RepositoryBase(TContext context)
        => Context = context ?? throw new ArgumentNullException(nameof(context));
    
}