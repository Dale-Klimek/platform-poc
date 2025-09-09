using Platform.Application.Common.Persistence;
using Platform.Domain.Legacy;

namespace Platform.Application.AssetClassFeature.Persistence;

public interface ILegacyAssetTypeRepository //: IRepository<AssetType>
{
    ILegacyUnitOfWork UnitOfWork { get; }
    void AddAssetType(AssetType assetType);
    void RemoveAssetType(AssetType assetType);
    ValueTask<AssetType?> GetAssetType(int id);
    Task<AssetType?> GetAssetType(Guid id, CancellationToken cancellationToken = default);
    
}