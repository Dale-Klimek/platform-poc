using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Platform.Domain.Legacy;

namespace Platform.Infrastructure.Persistence.Legacy.Configurations;

public class LegacyOutboxEntityTypeConfiguration : IEntityTypeConfiguration<LegacyOutbox>
{
    public void Configure(EntityTypeBuilder<LegacyOutbox> builder)
    {
        builder.HasKey(x => x.LegacyOutboxId);
        builder.HasIndex(x => x.OperationId).IsUnique();
        builder.Property(x => x.OperationId).IsRequired();
        builder.Property(x => x.JsonPayload).IsRequired().IsUnicode(false);
        builder.Property(x => x.HashOfIntent).IsUnicode(false).IsRequired().HasColumnType("VARBINARY(32)");
        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();
        builder.Property(x => x.AttemptCount).HasDefaultValue(0);
        builder.Property(x => x.VisibilityUtc).IsRequired().HasPrecision(3).HasDefaultValueSql("SYSDATETIMEOFFSET()");
        builder.Property(x => x.CreatedAtUtc).IsRequired().HasPrecision(3).HasDefaultValueSql("SYSDATETIMEOFFSET()");
        builder.Property(x => x.ErrorMessage).IsUnicode(false).HasMaxLength(8000);
        builder.HasIndex(x => new { x.Status, x.VisibilityUtc, x.LegacyOutboxId });
    }
}