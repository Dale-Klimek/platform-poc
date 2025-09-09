using Platform.Domain.Common;

namespace Platform.Domain.Legacy;

public sealed class AssetClass : BaseEntity
{
    public int AssetClassId { get; private set; }
    public Guid ExternalId   { get; private set; }          // cross-system id (infra)
    public string AssetClassName { get; set; } = string.Empty;
    public bool IsActive { get; private set; }
    
    public AssetClass(Guid externalId, string assetClassName, bool isActive)
    {
        if (externalId == Guid.Empty) throw new ArgumentException("ExternalId required.", nameof(externalId));
        ExternalId = externalId;
        AssetClassName = assetClassName;
        IsActive = isActive;
    }
    private AssetClass()
    {
        // EF Core
    }
}