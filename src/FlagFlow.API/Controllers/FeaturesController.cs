using FlagFlow.API.DTOs.Features;
using FlagFlow.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FlagFlow.API.Controllers;

[ApiController]
[Route("api/features")]
public sealed class FeaturesController : ControllerBase
{
    private readonly IFeatureFlagService _featureFlagService;

    public FeaturesController(
        IFeatureFlagService featureFlagService)
    {
        _featureFlagService = featureFlagService;
    }

    [HttpPost]
    [ProducesResponseType(
        typeof(FeatureFlagDetailResponse),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<FeatureFlagDetailResponse>>
        Create(
            [FromBody] CreateFeatureFlagRequest request,
            CancellationToken cancellationToken)
    {
        var response = await _featureFlagService.CreateAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = response.Id },
            response);
    }

    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<FeatureFlagResponse>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<
        IReadOnlyList<FeatureFlagResponse>>> GetAll(
            CancellationToken cancellationToken)
    {
        var response = await _featureFlagService.GetAllAsync(
            cancellationToken);

        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(
        typeof(FeatureFlagDetailResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FeatureFlagDetailResponse>>
        GetById(
            int id,
            CancellationToken cancellationToken)
    {
        var response = await _featureFlagService.GetByIdAsync(
            id,
            cancellationToken);

        return Ok(response);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(
        typeof(FeatureFlagDetailResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FeatureFlagDetailResponse>>
        Update(
            int id,
            [FromBody] UpdateFeatureFlagRequest request,
            CancellationToken cancellationToken)
    {
        var response = await _featureFlagService.UpdateAsync(
            id,
            request,
            cancellationToken);

        return Ok(response);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Archive(
        int id,
        CancellationToken cancellationToken)
    {
        await _featureFlagService.ArchiveAsync(
            id,
            cancellationToken);

        return NoContent();
    }
}