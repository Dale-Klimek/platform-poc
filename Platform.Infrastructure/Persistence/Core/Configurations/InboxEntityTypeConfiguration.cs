using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Platform.Domain.Platform;

namespace Platform.Infrastructure.Persistence.Core.Configurations;

internal sealed class InboxEntityTypeConfiguration : IEntityTypeConfiguration<Inbox>
{
    public void Configure(EntityTypeBuilder<Inbox> builder)
    {
        builder.HasKey(x => x.OperationId);
        builder.Property(x => x.AppliedAt).HasPrecision(3).IsRequired().HasDefaultValueSql("SYSDATETIMEOFFSET()");
    }
}