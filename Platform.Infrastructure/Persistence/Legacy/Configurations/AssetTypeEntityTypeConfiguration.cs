using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Platform.Domain.Legacy;

namespace Platform.Infrastructure.Persistence.Legacy.Configurations;

internal sealed class AssetTypeEntityTypeConfiguration : IEntityTypeConfiguration<AssetType>
{
    public void Configure(EntityTypeBuilder<AssetType> builder)
    {
        builder.HasKey(x => x.AssetTypeId);
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.ExternalId).IsRequired().ValueGeneratedNever();
        builder.HasIndex(x => x.ExternalId);
    }
}