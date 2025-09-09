using Platform.Domain.Platform;

namespace Platform.Application.Models.Requests;

public sealed record AssetClassRequestModel(string Name)
{
    public string? Description { get; set; }
}

public sealed record AssetClassResponse(string Id, string Name, string? Description)    // may add GlobalIdentifier
{
    public AssetClassResponse(AssetClass assetClass) : this(assetClass.Slug, assetClass.Name, assetClass.Description)
    {
        
    }
}