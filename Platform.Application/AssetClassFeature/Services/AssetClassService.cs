using Microsoft.Extensions.Logging;
using Platform.Application.AssetClassFeature.Persistence;
using Platform.Application.Common.Interfaces;
using Platform.Application.Models;
using Platform.Application.Models.Requests;
using Platform.Domain.Common;
using Platform.Domain.Exceptions;
using Platform.Domain.Platform;

namespace Platform.Application.AssetClassFeature.Services;

public interface IAssetClassService
{
    Task<AssetClassResponse> CreateAssetClass(AssetClassRequestModel requestModel, CancellationToken cancellationToken = default);
    Task UpdateAssetClass(string name, AssetClassRequestModel request, CancellationToken cancellationToken = default);
    Task DeleteAssetClass(string name, CancellationToken cancellationToken = default);
    Task<AssetClassResponse?> GetAssetClass(string name, CancellationToken cancellationToken = default);
    Task<IEnumerable<AssetClassResponse>> GetAssetClasses(CancellationToken cancellationToken = default);
}

internal sealed class AssetClassService : IAssetClassService
{
    private readonly ILogger<AssetClassService> _logger;
    private readonly ICoreAssetClassRepository _coreRepository;
    private readonly ILegacyAssetTypeRepository _legacyRepository;
    private readonly IFinalizeReservationService _finalizeReservationService;
    private readonly IReservationService<AssetClass, ICoreAssetClassRepository> _reservationService;

    public AssetClassService(ILogger<AssetClassService> logger, ICoreAssetClassRepository coreRepository, ILegacyAssetTypeRepository legacyRepository, IFinalizeReservationService finalizeReservationService, IReservationService<AssetClass, ICoreAssetClassRepository> reservationService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _coreRepository = coreRepository ?? throw new ArgumentNullException(nameof(coreRepository));
        _legacyRepository = legacyRepository ?? throw new ArgumentNullException(nameof(legacyRepository));
        _finalizeReservationService = finalizeReservationService ?? throw new ArgumentNullException(nameof(finalizeReservationService));
        _reservationService = reservationService ?? throw new ArgumentNullException(nameof(reservationService));
    }

    public async Task<AssetClassResponse> CreateAssetClass(AssetClassRequestModel requestModel, CancellationToken cancellationToken = default)
    {
        var operationId = Guid.NewGuid();
        var model = requestModel.ToCoreModel(operationId);  // reusing the same operationId for external id
        

        try
        {
            await _reservationService.ValidateAndReserveAsync(operationId, (repo, ct) =>
            { 
                repo.AddAssetClass(model);
                return Task.FromResult((Intent.Create, model));
            }, cancellationToken);
        }
        catch (UniqueException e)
        {
            var failure = new ConflictFailure(nameof(AssetClassRequestModel.Name), "Asset Class Name already exists", requestModel.Name);
            throw new ConflictException(nameof(AssetClass), [failure], e);
        }
        
        var legacyModel = requestModel.ToLegacyModel(operationId);
        _legacyRepository.AddAssetType(legacyModel);
        await _legacyRepository.UnitOfWork.SaveChangesAsync(operationId, cancellationToken);
       await FinalizeReservation(operationId, cancellationToken);

       return new AssetClassResponse(model);
    }
    
    public async Task UpdateAssetClass(string name, AssetClassRequestModel request, CancellationToken cancellationToken = default)
    {
        var operationId = Guid.NewGuid();
        AssetClass? model = null;

        try
        {
            await _reservationService.ValidateAndReserveAsync(operationId, async (repo, ct) =>
            {
                model = await repo.GetAssetClass(name, ct);
                if (model is null)
                    throw new NotFoundException("Asset Class not found");
                model.UpdateCoreModel(request);
                return (Intent.Update, model);
            }, cancellationToken);
        }
        catch (UniqueException e)
        {
            var failure = new ConflictFailure(nameof(AssetClassRequestModel.Name), "Asset Class Name already exists", request.Name);
            throw new ConflictException(nameof(AssetClass), [failure], e);
        }
        
        var legacyModel = await _legacyRepository.GetAssetType(model!.ExternalId, cancellationToken: cancellationToken);
        if (legacyModel is null)
            throw new NotFoundException("Asset Class not found");
        legacyModel.UpdateLegacyModel(request);
        
        await _legacyRepository.UnitOfWork.SaveChangesAsync(operationId, cancellationToken);
        await FinalizeReservation(operationId, cancellationToken);
    }
    
    public async Task DeleteAssetClass(string name, CancellationToken cancellationToken = default)
    {
        var operationId = Guid.NewGuid();

        var model = await _reservationService.ValidateAndReserveAsync(operationId, async (repo, ct) =>
        {
            var assetClass = await repo.GetAssetClass(name, ct);
            if (assetClass is null)
                throw new NotFoundException("Asset Class not found");
            repo.RemoveAssetClass(assetClass);
            return (Intent.Delete, assetClass);
        }, cancellationToken);
        
        
        var legacyModel = await _legacyRepository.GetAssetType(model.ExternalId, cancellationToken: cancellationToken);
        if (legacyModel is null)
            throw new NotFoundException("Asset Class not found");
        _legacyRepository.RemoveAssetType(legacyModel);
        await _legacyRepository.UnitOfWork.SaveChangesAsync(operationId, cancellationToken);
        await FinalizeReservation(operationId, cancellationToken);
    }
    
    public async Task<AssetClassResponse?> GetAssetClass(string name, CancellationToken cancellationToken = default)
    {
        var result = await _coreRepository.GetAssetClass(name, cancellationToken);
        return result is null ? null : new AssetClassResponse(result);
    }
    
    public async Task<IEnumerable<AssetClassResponse>> GetAssetClasses(CancellationToken cancellationToken = default)
    {
        var result = await _coreRepository.GetAssetClasses(cancellationToken);
        return result.Select(x => new AssetClassResponse(x));
    }
    
    private async Task FinalizeReservation(Guid operationId, CancellationToken cancellationToken)
    {
        try
        {
            await _finalizeReservationService.FinalizeReservation(operationId, cancellationToken);
        }
        catch(Exception e)
        {
            _logger.LogError("Failed to finalize reservation");
        }
    }
}