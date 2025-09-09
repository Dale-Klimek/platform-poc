using Microsoft.EntityFrameworkCore;
using Platform.Application.AssetGroupFeature.Persistence;
using Platform.Application.Common.Persistence;
using Platform.Domain.Legacy;
using Platform.Infrastructure.Persistence.Common;

namespace Platform.Infrastructure.Persistence.Legacy.Repositories;

internal sealed class LegacyAssetClassRepository(LegacyContext context)
    : RepositoryBase<LegacyContext, AssetClass>(context), ILegacyAssetClassRepository
{
    public new ILegacyUnitOfWork UnitOfWork => Context;

    public Task<List<AssetClass>> GetAssetClasses(CancellationToken cancellationToken = default) =>
        Context.AssetClasses.AsNoTracking().ToListAsync(cancellationToken);
    
    public Task<AssetClass?> GetAssetClass(Guid id, CancellationToken cancellationToken = default) =>
        Context.AssetClasses.SingleOrDefaultAsync(x => x.ExternalId == id, cancellationToken);

    public void AddAssetClass(AssetClass assetClass) =>
        Context.AssetClasses.Add(assetClass);
        
    public void RemoveAssetClass(AssetClass assetClass) =>
        Context.AssetClasses.Remove(assetClass);
}