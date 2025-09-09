using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Platform.Domain.Legacy;

namespace Platform.Infrastructure.Persistence.Legacy.Configurations;

internal sealed class AssetClassEntityTypeConfiguration : IEntityTypeConfiguration<AssetClass>
{
    public void Configure(EntityTypeBuilder<AssetClass> builder)
    {
        builder.HasKey(x => x.AssetClassId);
        builder.Property(p => p.AssetClassName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.ExternalId).IsRequired().ValueGeneratedNever();
        builder.HasIndex(x => x.ExternalId);
    }
}