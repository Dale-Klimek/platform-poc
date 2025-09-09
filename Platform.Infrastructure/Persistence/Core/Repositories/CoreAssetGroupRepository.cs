using Microsoft.EntityFrameworkCore;
using Platform.Application.AssetGroupFeature.Persistence;
using Platform.Domain.Platform;
using Platform.Infrastructure.Persistence.Common;

namespace Platform.Infrastructure.Persistence.Core.Repositories;

internal sealed class CoreAssetGroupRepository(CoreContext context)
    : RepositoryBase<CoreContext, AssetGroup>(context), ICoreAssetGroupRepository
{
    public async Task<List<AssetGroup>> GetAssetGroups(CancellationToken cancellationToken = default) =>
        await Context.AssetGroups.AsNoTracking().ToListAsync(cancellationToken);
    
    public void AddAssetGroup(AssetGroup assetGroup) =>
        Context.AssetGroups.Add(assetGroup);
    
    public void RemoveAssetGroup(AssetGroup assetGroup) =>
        Context.AssetGroups.Remove(assetGroup);
    
    public Task<AssetGroup?> GetAssetGroup(string id, CancellationToken cancellationToken = default) =>
        Context.AssetGroups.SingleOrDefaultAsync(x => x.Slug == id, cancellationToken);
}