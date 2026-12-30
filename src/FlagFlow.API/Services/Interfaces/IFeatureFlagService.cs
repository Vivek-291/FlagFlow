using FlagFlow.API.DTOs.Features;

namespace FlagFlow.API.Services.Interfaces;

public interface IFeatureFlagService
{
    Task<FeatureFlagDetailResponse> CreateAsync(
        CreateFeatureFlagRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FeatureFlagResponse>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<FeatureFlagDetailResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<FeatureFlagDetailResponse> UpdateAsync(
        int id,
        UpdateFeatureFlagRequest request,
        CancellationToken cancellationToken = default);

    Task ArchiveAsync(
        int id,
        CancellationToken cancellationToken = default);
}