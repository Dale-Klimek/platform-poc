using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Platform.Domain.Platform;

namespace Platform.Infrastructure.Persistence.Core.Configurations;

internal sealed class AssetGroupEntityTypeConfiguration : IEntityTypeConfiguration<AssetGroup>
{
    public void Configure(EntityTypeBuilder<AssetGroup> builder)
    {
        builder.Property(x => x.AssetGroupId).UseIdentityColumn();
        builder.HasKey(x => x.AssetGroupId);
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired().IsUnicode(false);
        builder.HasIndex(x => x.Name).IsUnique();
        builder.Property(x => x.Description).HasMaxLength(100).IsUnicode(false);
        builder.Property(x => x.ExternalId).IsRequired().ValueGeneratedNever();
        builder.Property(x => x.Slug).IsRequired().HasMaxLength(200).IsUnicode(false);
        builder.HasIndex(x => x.Slug);
        builder.HasIndex(x => x.ExternalId);
    }
}