using Platform.Domain.Platform;

namespace Platform.Application.Models.Requests;

public sealed record AssetGroupRequestModel(string Name)
{
    public string? Description { get; set; }
}

public sealed record AssetGroupResponse(string Id, string Name, string? Description)
{
    public AssetGroupResponse(AssetGroup assetGroup) : this(assetGroup.Slug, assetGroup.Name, assetGroup.Description)
    {
        
    }
}
