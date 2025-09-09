using Platform.Domain.Common;

namespace Platform.Domain.Legacy;

public sealed class AssetType : BaseEntity
{
    public int AssetTypeId { get; private set; }
    
    public Guid ExternalId   { get; private set; }          // cross-system id (infra)
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    
    public AssetType(Guid externalId, string name, bool isActive)
    {
        if (externalId == Guid.Empty) throw new ArgumentException("ExternalId required.", nameof(externalId));
        ExternalId = externalId;
        Name = name;
        IsActive = isActive;
    }
    private AssetType()
    {
        // EF Core
    }
}