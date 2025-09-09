namespace Platform.Application.Models.Requests;

public sealed record AssetSectorRequestModel(string Name)
{
    public string? Description { get; set; }
}