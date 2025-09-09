using Platform.Domain.Common;

namespace Platform.Domain.Platform;

public sealed class AssetSector : BaseUpdatedAuditableEntity
{
    public byte AssetSectorId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; set; }

    public AssetSector(string name, string? description)
    {
        Name = name;
        Description = description;
    }
    
    private AssetSector()
    {
        // EF Core
    }
}