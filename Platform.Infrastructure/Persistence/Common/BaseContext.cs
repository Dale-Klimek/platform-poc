using EntityFramework.Exceptions.Common;
using Microsoft.EntityFrameworkCore;
using Platform.Application.Common.Persistence;
using Platform.Domain.Common;
using Platform.Domain.Exceptions;

namespace Platform.Infrastructure.Persistence.Common;

public abstract class BaseContext(DbContextOptions options) : DbContext(options), IUnitOfWork
{
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (UniqueConstraintException e)
        {
            throw new UniqueException(e.SchemaQualifiedTableName, e.ConstraintProperties, e);    
        }
    }
    
    public async Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        var transaction = await Database.BeginTransactionAsync(cancellationToken);
        return new Transaction(transaction);
    }
    
    protected static ModelBuilder ApplyConfigurationToBaseAuditableEntity(ModelBuilder modelBuilder)
    {
        var auditableEntityType = modelBuilder.Model.GetEntityTypes()
            .Where(t => typeof(BaseCreatedAuditableEntity).IsAssignableFrom(t.ClrType));

        foreach (var entityType in auditableEntityType)
        {
            var entityTypeBuilder = modelBuilder.Entity(entityType.ClrType);
            modelBuilder.Entity(entityType.ClrType).Property(nameof(BaseCreatedAuditableEntity.DateCreated))
                .HasPrecision(2)
                .IsRequired()
                .HasDefaultValueSql("SYSDATETIMEOFFSET()")
                .HasAnnotation("SqlServer:DefaultConstraintName", $"DF_{entityType.ClrType}_DateCreated");
            modelBuilder.Entity(entityType.ClrType).Property(nameof(BaseCreatedAuditableEntity.CreatedBy))
                .IsUnicode(false)
                .HasMaxLength(100)
                .IsRequired()
                .HasDefaultValueSql("SUSER_SNAME()")
                .HasAnnotation("SqlServer:DefaultConstraintName", $"DF_{entityType.ClrType}_CreatedBy");

            if (entityType.ClrType.IsAssignableTo(typeof(BaseUpdatedAuditableEntity)))
            {
                modelBuilder.Entity(entityType.ClrType).Property(nameof(BaseUpdatedAuditableEntity.UpdatedBy))
                    .IsUnicode(false)
                    .HasMaxLength(100)
                    .IsRequired()
                    .HasDefaultValueSql("SUSER_SNAME()")
                    .HasAnnotation("SqlServer:DefaultConstraintName", $"DF_{entityType.ClrType}_UpdatedBy");
                
                modelBuilder.Entity(entityType.ClrType).Property(nameof(BaseUpdatedAuditableEntity.DateUpdated))
                    .HasPrecision(2)
                    .IsRequired()
                    .HasDefaultValueSql("SYSDATETIMEOFFSET()")
                    .HasAnnotation("SqlServer:DefaultConstraintName", $"DF_{entityType.ClrType}_DateUpdated");
            }

            entityTypeBuilder.Property<byte[]>("_rowVersion")
                .HasColumnName("RowVersion")
                .IsRowVersion()
                .IsRequired()
                .HasColumnType("RowVersion");   
        }
        return modelBuilder;
    }

    public override int SaveChanges()
    {
        try
        {
            return base.SaveChanges();
        }
        catch (UniqueConstraintException e)
        {
            throw new UniqueException(e.SchemaQualifiedTableName, e.ConstraintProperties, e);
        }
    }
    
    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
        catch (UniqueConstraintException e)
        {
            throw new UniqueException(e.SchemaQualifiedTableName, e.ConstraintProperties, e);    
        }
        
    }
}