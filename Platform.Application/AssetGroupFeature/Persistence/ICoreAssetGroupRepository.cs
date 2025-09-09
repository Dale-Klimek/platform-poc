using Platform.Application.Common.Persistence;
using Platform.Domain.Platform;

namespace Platform.Application.AssetGroupFeature.Persistence;

public interface ICoreAssetGroupRepository : IRepository<AssetGroup>
{
    Task<List<AssetGroup>> GetAssetGroups(CancellationToken cancellationToken = default);
    void AddAssetGroup(AssetGroup assetGroup);
    void RemoveAssetGroup(AssetGroup assetGroup);
    Task<AssetGroup?> GetAssetGroup(string id, CancellationToken cancellationToken = default);
    //IUnitOfWork UnitOfWork { get; }
}