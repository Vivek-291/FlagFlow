using FlagFlow.API.DTOs.Features;
using FlagFlow.API.DTOs.Targets;
using FlagFlow.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FlagFlow.API.Controllers;

[ApiController]
[Route("api/features/{featureId:int}/environments")]
public sealed class FeatureConfigurationsController
    : ControllerBase
{
    private readonly IFeatureConfigurationService
        _configurationService;

    public FeatureConfigurationsController(
        IFeatureConfigurationService configurationService)
    {
        _configurationService = configurationService;
    }

    [HttpPut("{environmentId:int}")]
    [ProducesResponseType(
        typeof(FeatureConfigurationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FeatureConfigurationResponse>>
        Update(
            int featureId,
            int environmentId,
            [FromBody] UpdateFeatureConfigurationRequest request,
            CancellationToken cancellationToken)
    {
        var response = await _configurationService.UpdateAsync(
            featureId,
            environmentId,
            request,
            cancellationToken);

        return Ok(response);
    }

    [HttpPost("{environmentId:int}/targets")]
    [ProducesResponseType(
        typeof(FeatureTargetResponse),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<FeatureTargetResponse>>
        AddTarget(
            int featureId,
            int environmentId,
            [FromBody] CreateFeatureTargetRequest request,
            CancellationToken cancellationToken)
    {
        var response = await _configurationService.AddTargetAsync(
            featureId,
            environmentId,
            request,
            cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            response);
    }

    [HttpDelete(
        "{environmentId:int}/targets/{targetId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveTarget(
        int featureId,
        int environmentId,
        int targetId,
        CancellationToken cancellationToken)
    {
        await _configurationService.RemoveTargetAsync(
            featureId,
            environmentId,
            targetId,
            cancellationToken);

        return NoContent();
    }
}