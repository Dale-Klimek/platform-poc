using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Platform.Domain.Legacy;

namespace Platform.Infrastructure.Persistence.Legacy.Configurations;

public class SectorTypeEntityTypeConfiguration : IEntityTypeConfiguration<SectorType>
{
    public void Configure(EntityTypeBuilder<SectorType> builder)
    {
        builder.HasKey(p => p.SectorTypeId);
        builder.Property(p => p.Name).HasMaxLength(100).IsRequired();
    }
}