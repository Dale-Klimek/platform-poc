using Microsoft.EntityFrameworkCore;
using Platform.Application.AssetClassFeature.Persistence;
using Platform.Domain.Platform;
using Platform.Infrastructure.Persistence.Common;

namespace Platform.Infrastructure.Persistence.Core.Repositories;

internal sealed class CoreAssetClassRepository(CoreContext context) 
    : RepositoryBase<CoreContext, AssetClass>(context), ICoreAssetClassRepository
{
    public void AddAssetClass(AssetClass assetClass) =>
        Context.AssetClasses.Add(assetClass);
    public void RemoveAssetClass(AssetClass assetClass) =>
        Context.AssetClasses.Remove(assetClass);
    public Task<List<AssetClass>> GetAssetClasses(CancellationToken cancellationToken = default) =>
        Context.AssetClasses.AsNoTracking().ToListAsync(cancellationToken);
    public Task<AssetClass?> GetAssetClass(string slug, CancellationToken cancellationToken = default) =>
        Context.AssetClasses.SingleOrDefaultAsync(x => x.Slug == slug, cancellationToken);
}