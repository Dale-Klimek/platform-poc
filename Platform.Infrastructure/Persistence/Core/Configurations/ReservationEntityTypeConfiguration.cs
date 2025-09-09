using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Platform.Domain.Platform;

namespace Platform.Infrastructure.Persistence.Core.Configurations;

public class ReservationEntityTypeConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.HasKey(x => x.OperationId);
        builder.Property(x => x.PayloadJson).IsUnicode(false).IsRequired();
        builder.Property(x => x.HashOfIntent).IsUnicode(false).IsRequired().HasColumnType("VARBINARY(32)");
        builder.Property(x => x.ReservedAtUtc).IsRequired().HasPrecision(3).HasDefaultValueSql("SYSDATETIMEOFFSET()");
        builder.Property(x => x.ExpiresAtUtc).IsRequired().HasPrecision(3);
        builder.HasIndex(x => x.ExpiresAtUtc);
    }
}