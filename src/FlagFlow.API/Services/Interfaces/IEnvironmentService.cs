using FlagFlow.API.DTOs.Environments;

namespace FlagFlow.API.Services.Interfaces;

public interface IEnvironmentService
{
    Task<IReadOnlyList<EnvironmentResponse>> GetAllAsync(
        CancellationToken cancellationToken = default);
}