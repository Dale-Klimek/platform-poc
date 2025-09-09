using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Platform.Domain.Platform;

namespace Platform.Infrastructure.Persistence.Core.Configurations;

internal sealed class AssetSectorEntityTypeConfiguration : IEntityTypeConfiguration<AssetSector>
{
    public void Configure(EntityTypeBuilder<AssetSector> builder)
    {
        builder.Property(x => x.AssetSectorId).UseIdentityColumn();
        builder.HasKey(x => x.AssetSectorId);
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired().IsUnicode(false);
        builder.HasIndex(x => x.Name).IsUnique();
        builder.Property(x => x.Description).HasMaxLength(100).IsUnicode(false);
    }
}