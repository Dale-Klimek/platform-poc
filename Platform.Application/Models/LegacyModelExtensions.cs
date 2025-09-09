using Platform.Application.Models.Requests;
using Platform.Domain.Legacy;

namespace Platform.Application.Models;

internal static class LegacyModelExtensions
{
    internal static AssetType ToLegacyModel(this AssetClassRequestModel requestModel, Guid globalIdentifier) =>
         new AssetType(globalIdentifier, requestModel.Name, false);

    internal static void UpdateLegacyModel(this AssetType model, AssetClassRequestModel request)
    {
        model.Name = request.Name;
    }

    internal static AssetClass ToLegacyModel(this AssetGroupRequestModel requestModel, Guid globalIdentifier) =>
        new AssetClass(globalIdentifier, requestModel.Name, false);
    
    internal static void UpdateLegacyModel(this AssetClass model, AssetGroupRequestModel request)
    {
        model.AssetClassName = request.Name;
    }
    
    internal static SectorType ToLegacyModel(this AssetSectorRequestModel requestModel) =>
        new SectorType(requestModel.Name, false);

    internal static void UpdateLegacyModel(this SectorType model, AssetSectorRequestModel requestModel)
    {
        model.Name = requestModel.Name;
    }
}