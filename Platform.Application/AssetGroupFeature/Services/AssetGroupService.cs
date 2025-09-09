using Microsoft.Extensions.Logging;
using Platform.Application.AssetGroupFeature.Persistence;
using Platform.Application.Common.Interfaces;
using Platform.Application.Models;
using Platform.Application.Models.Requests;
using Platform.Domain.Common;
using Platform.Domain.Exceptions;
using Platform.Domain.Platform;

namespace Platform.Application.AssetGroupFeature.Services;

public interface IAssetGroupService
{
    Task<List<AssetGroupResponse>> GetAssetGroups(CancellationToken cancellationToken = default);
    Task<AssetGroupResponse?> GetAssetGroup(string id, CancellationToken cancellationToken = default);

    Task<AssetGroupResponse> CreateAssetGroup(AssetGroupRequestModel requestModel,
        CancellationToken cancellationToken = default);

    Task UpdateAssetGroup(string id, AssetGroupRequestModel requestModel,
        CancellationToken cancellationToken = default);

    Task DeleteAssetGroup(string id, CancellationToken cancellationToken = default);
}

internal sealed class AssetGroupService : IAssetGroupService
{
    private readonly ILogger<AssetGroupService> _logger;
    private readonly ICoreAssetGroupRepository _coreRepository;
    private readonly IReservationService<AssetGroup, ICoreAssetGroupRepository> _reservationService;
    private readonly ILegacyAssetClassRepository _legacyRepository;
    private readonly IFinalizeReservationService _finalizeReservationService;

    public AssetGroupService(ILogger<AssetGroupService> logger, ICoreAssetGroupRepository coreRepository, IReservationService<AssetGroup, ICoreAssetGroupRepository> reservationService, ILegacyAssetClassRepository legacyRepository, IFinalizeReservationService finalizeReservationService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _coreRepository = coreRepository ?? throw new ArgumentNullException(nameof(coreRepository));
        _reservationService = reservationService ?? throw new ArgumentNullException(nameof(reservationService));
        _legacyRepository = legacyRepository ?? throw new ArgumentNullException(nameof(legacyRepository));
        _finalizeReservationService = finalizeReservationService ?? throw new ArgumentNullException(nameof(finalizeReservationService));
    }

    public async Task<List<AssetGroupResponse>> GetAssetGroups(CancellationToken cancellationToken = default)
    {
        var model = await _coreRepository.GetAssetGroups(cancellationToken);
        return model.Select(x => new AssetGroupResponse(x)).ToList();
    }

    public async Task<AssetGroupResponse?> GetAssetGroup(string id, CancellationToken cancellationToken = default)
    {
        var model = await _coreRepository.GetAssetGroup(id, cancellationToken);
        return model is null ? null : new AssetGroupResponse(model);
    }

    public async Task<AssetGroupResponse> CreateAssetGroup(AssetGroupRequestModel requestModel,
        CancellationToken cancellationToken = default)
    {
        var operationId = Guid.NewGuid();
        var model = requestModel.ToCoreModel(operationId);
        
        try
        {
            await _reservationService.ValidateAndReserveAsync(operationId,  (repo, ct) =>
            {
                repo.AddAssetGroup(model);
                return Task.FromResult((Intent.Create, model));
            }, cancellationToken);
        }
        catch (UniqueException e)
        {
            var failure = new ConflictFailure(nameof(AssetGroupRequestModel.Name), "Asset Group Name already exists", requestModel.Name);
            throw new ConflictException(nameof(AssetGroup), [failure], e);
        }

        
        var legacyModel = requestModel.ToLegacyModel(operationId);
        _legacyRepository.AddAssetClass(legacyModel);
        await _legacyRepository.UnitOfWork.SaveChangesAsync(operationId, cancellationToken);

       await FinalizeReservation(operationId, cancellationToken);

        return new AssetGroupResponse(model);
    }

    public async Task UpdateAssetGroup(string id, AssetGroupRequestModel requestModel,
        CancellationToken cancellationToken = default)
    {
        
        AssetGroup? model = null;
        var operationId = Guid.NewGuid();

        try
        {
            model = await _reservationService.ValidateAndReserveAsync(operationId, async (repo, ct) =>
            {
                var assetGroup = await repo.GetAssetGroup(id, ct);
                if (assetGroup is null)
                    throw new NotFoundException("Asset Group not found");
                assetGroup.UpdateCoreModel(requestModel);
                return (Intent.Update, assetGroup);
            }, cancellationToken);
        }
        catch (UniqueException e)
        {
            var failure = new ConflictFailure(nameof(AssetGroupRequestModel.Name), "Asset Group Name already exists", requestModel.Name);
            throw new ConflictException(nameof(AssetGroup), [failure], e);
        }
        var legacyModel = await _legacyRepository.GetAssetClass(model.ExternalId, cancellationToken: cancellationToken);
        if (legacyModel is null)
            throw new NotFoundException("Asset Type not found");
        legacyModel.UpdateLegacyModel(requestModel);
        
        await _legacyRepository.UnitOfWork.SaveChangesAsync(operationId, cancellationToken);

        await FinalizeReservation(operationId, cancellationToken);
        
    }
    
    public async Task DeleteAssetGroup(string id, CancellationToken cancellationToken = default)
    {
        var operationId = Guid.NewGuid();
        
        var model = await _reservationService.ValidateAndReserveAsync(operationId, async (repo, ct) =>
        {
            var model = await repo.GetAssetGroup(id, ct);
            if (model is null)
                throw new NotFoundException("Asset Group not found");
            repo.RemoveAssetGroup(model);
            return (Intent.Delete, model);
        }, cancellationToken);
        
        var legacyModel = await _legacyRepository.GetAssetClass(model.ExternalId, cancellationToken: cancellationToken);
        if (legacyModel is null)
            throw new NotFoundException("Asset Type not found");
        
        _legacyRepository.RemoveAssetClass(legacyModel);
        
        await _legacyRepository.UnitOfWork.SaveChangesAsync(operationId, cancellationToken);
        await FinalizeReservation(operationId, cancellationToken);
    }

    private async Task FinalizeReservation(Guid operationId, CancellationToken cancellationToken)
    {
        try
        {
            await _finalizeReservationService.FinalizeReservation(operationId, cancellationToken);
        }
        catch
        {
            _logger.LogError("Failed to finalize reservation");
        }
    }
}