using Platform.Application.Common.Persistence;
using Platform.Domain.Platform;

namespace Platform.Application.AssetClassFeature.Persistence;

public interface ICoreAssetClassRepository : IRepository<AssetClass>
{
    void AddAssetClass(AssetClass assetClass);
    void RemoveAssetClass(AssetClass assetClass);
    Task<List<AssetClass>> GetAssetClasses(CancellationToken cancellationToken = default);
    //ValueTask<AssetClass?> GetAssetClass(int id);
    Task<AssetClass?> GetAssetClass(string slug, CancellationToken cancellationToken = default);
}