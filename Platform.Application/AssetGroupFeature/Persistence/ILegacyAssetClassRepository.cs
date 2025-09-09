using Platform.Application.Common.Persistence;
using Platform.Domain.Legacy;

namespace Platform.Application.AssetGroupFeature.Persistence;

public interface ILegacyAssetClassRepository 
{
    ILegacyUnitOfWork UnitOfWork { get; }
    Task<List<AssetClass>> GetAssetClasses(CancellationToken cancellationToken = default);
    Task<AssetClass?> GetAssetClass(Guid id, CancellationToken cancellationToken = default);
    void AddAssetClass(AssetClass assetClass);
    void RemoveAssetClass(AssetClass assetClass);
}