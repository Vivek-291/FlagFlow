using FlagFlow.API.DTOs.Features;
using FlagFlow.API.DTOs.Targets;

namespace FlagFlow.API.Services.Interfaces;

public interface IFeatureConfigurationService
{
    Task<FeatureConfigurationResponse> UpdateAsync(
        int featureId,
        int environmentId,
        UpdateFeatureConfigurationRequest request,
        CancellationToken cancellationToken = default);

    Task<FeatureTargetResponse> AddTargetAsync(
        int featureId,
        int environmentId,
        CreateFeatureTargetRequest request,
        CancellationToken cancellationToken = default);

    Task RemoveTargetAsync(
        int featureId,
        int environmentId,
        int targetId,
        CancellationToken cancellationToken = default);
}