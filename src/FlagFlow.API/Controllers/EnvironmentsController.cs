using FlagFlow.API.DTOs.Environments;
using FlagFlow.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FlagFlow.API.Controllers;

[ApiController]
[Route("api/environments")]
public sealed class EnvironmentsController : ControllerBase
{
    private readonly IEnvironmentService _environmentService;

    public EnvironmentsController(
        IEnvironmentService environmentService)
    {
        _environmentService = environmentService;
    }

    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<EnvironmentResponse>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<
        IReadOnlyList<EnvironmentResponse>>> GetAll(
            CancellationToken cancellationToken)
    {
        var response = await _environmentService.GetAllAsync(
            cancellationToken);

        return Ok(response);
    }
}