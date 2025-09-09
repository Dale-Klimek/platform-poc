using Platform.Application.Models.Requests;
using Platform.Domain.Platform;


namespace Platform.Application.Models;

internal static class CoreModelExtensions
{
    internal static AssetClass ToCoreModel(this AssetClassRequestModel requestModel, Guid globalIdentifier) =>
        new AssetClass(globalIdentifier, requestModel.Name, requestModel.Description);

    internal static void UpdateCoreModel(this AssetClass model, AssetClassRequestModel request)
    {
        model.Rename(request.Name);
        model.Description = request.Description;
    }
    
    
    internal static AssetGroup ToCoreModel(this AssetGroupRequestModel requestModel, Guid globalIdentifier) =>
        new AssetGroup(globalIdentifier, requestModel.Name, requestModel.Description);
    
    internal static void UpdateCoreModel(this AssetGroup model, AssetGroupRequestModel requestModel)
    {
        model.Rename(requestModel.Name);
        model.Description = requestModel.Description;
    }
    
    internal static AssetSector ToCoreModel(this AssetSectorRequestModel requestModel) =>
        new AssetSector(requestModel.Name, requestModel.Description);
    
}