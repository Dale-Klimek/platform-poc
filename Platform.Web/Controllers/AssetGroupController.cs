using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using Platform.Application.AssetGroupFeature.Services;
using Platform.Application.Models.Requests;

namespace Platform.Web.Controllers;

[ApiController]
[ApiVersion(1)]
[Route("v{version:apiVersion}/asset-groups")]
public class AssetGroupController : ControllerBase
{
    private readonly IAssetGroupService _service;

    public AssetGroupController(IAssetGroupService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    // GET: api/asset-groups
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<AssetGroupResponse>>> GetAll()
        => Ok( await _service.GetAssetGroups());

    // GET: api/asset-groups/{id}
    [HttpGet(@"{id:regex(^[[a-zA-Z0-9-]]+$)}", Name = "GetAssetGroupById")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AssetGroupResponse>> GetById(string id, CancellationToken cancellationToken)
    {
        var result = await _service.GetAssetGroup(id, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    // POST: api/asset-groups
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AssetGroupResponse>> Create([FromBody] AssetGroupRequestModel request)
    {
        var response = await _service.CreateAssetGroup(request);

        return CreatedAtRoute("GetAssetGroupById", new { version = "1.0", response.Id }, response);
    }

    // PUT: api/asset-groups/{id}
    [HttpPut(@"{id:regex(^[[a-zA-Z0-9-]]+$)}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(string id, [FromBody] AssetGroupRequestModel request)
    {
        await _service.UpdateAssetGroup(id, request);

        return NoContent();
    }

    // DELETE: api/asset-groups/{id}
    [HttpDelete(@"{id:regex(^[[a-zA-Z0-9-]]+$)}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string id)
    {
        await _service.DeleteAssetGroup(id);
        return NoContent();
    }
}
