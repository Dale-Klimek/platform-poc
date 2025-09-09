using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

using Asp.Versioning;
using Asp.Versioning.Builder;
using Platform.Application.AssetClassFeature.Services;
using Platform.Application.Models.Requests;

namespace Platform.Web.Endpoints;

public static class AssetClass
{
    public static IEndpointRouteBuilder MapAssetClassEndpoints(this IEndpointRouteBuilder routes)
    {
        // Configure API versioning (v1)
        var versionSet = routes.NewApiVersionSet()
            .HasApiVersion(new ApiVersion(1, 0))
            .ReportApiVersions()
            .Build();

        var group = routes
            .MapGroup("/v{version:apiVersion}/asset-classes")
            .WithTags("Asset Classes")
            .WithApiVersionSet(versionSet)
            .MapToApiVersion(1.0);

        // GET /v{version}/asset-classes
        group.MapGet("/", async (IAssetClassService service, CancellationToken ct) => Results.Ok(await service.GetAssetClasses(ct)));

        // GET /asset-classes/{id}
        group.MapGet("/{id:regex(^[a-zA-Z0-9-]+$)}", async (string id, IAssetClassService service, CancellationToken ct) =>
        {
            var result = await service.GetAssetClass(id, ct);
            return result is null ? Results.NotFound() : Results.Ok(result);
        });

        // POST /asset-classes
        group.MapPost("/", async (AssetClassRequestModel requestModel, IAssetClassService service, CancellationToken ct) =>
        {
            var model = await service.CreateAssetClass(requestModel, ct);
            return Results.Created($"/asset-classes/{model.Id}", model);
        });

        // PUT /asset-classes/{id}
        group.MapPut("/{id:regex(^[a-zA-Z0-9-]+$)}", async (string id, AssetClassRequestModel request, IAssetClassService service, CancellationToken ct) =>
        {
            await service.UpdateAssetClass(id, request, ct);
            return Results.NoContent();
        });

        // DELETE /asset-classes/{id}
        group.MapDelete("/{id:regex(^[a-zA-Z0-9-]+$)}", async (string id, IAssetClassService service, CancellationToken ct) =>
        {
            await service.DeleteAssetClass(id, ct);
            return Results.NoContent();
        });

        return routes;
    }
}