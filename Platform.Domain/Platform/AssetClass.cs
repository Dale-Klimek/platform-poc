using Platform.Domain.Common;
using Platform.Domain.Extensions;

namespace Platform.Domain.Platform;

public sealed class AssetClass: BaseUpdatedAuditableEntity
{
    public short AssetClassId { get; private set; }
    public Guid ExternalId { get; private set; }            // cross-system id (infra)
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string? Description { get; set; }

    public AssetClass(Guid externalId, string name, string? description = null)
    {
        if (externalId == Guid.Empty) throw new ArgumentException("ExternalId required.", nameof(externalId));
        ExternalId = externalId;
        Name = name;
        Description = description;
        Rename(name);
    }

    private AssetClass()
    {
        // EF Core
    }
    
    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Name required.", nameof(newName));
        Name = newName.Trim();
        Slug = Name.ToKebabCaseUrl();
    }
}