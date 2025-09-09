using Microsoft.EntityFrameworkCore;
using Platform.Application.AssetClassFeature.Persistence;
using Platform.Application.Common.Persistence;
using Platform.Domain.Legacy;
using Platform.Infrastructure.Persistence.Common;

namespace Platform.Infrastructure.Persistence.Legacy.Repositories;

internal sealed class LegacyAssetTypeRepository(LegacyContext context)
    : RepositoryBase<LegacyContext, AssetType>(context), ILegacyAssetTypeRepository
{
    public new ILegacyUnitOfWork UnitOfWork => Context;

    public void AddAssetType(AssetType assetType) =>
        Context.AssetTypes.Add(assetType);
    
    public void RemoveAssetType(AssetType assetType) =>
        Context.AssetTypes.Remove(assetType);
    
    public ValueTask<AssetType?> GetAssetType(int id) =>
        Context.AssetTypes.FindAsync(id);
    
    public Task<AssetType?> GetAssetType(Guid id, CancellationToken cancellationToken = default) =>
        Context.AssetTypes.SingleOrDefaultAsync(x => x.ExternalId == id, cancellationToken);

}