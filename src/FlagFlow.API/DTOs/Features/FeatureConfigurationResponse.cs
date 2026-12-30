using FlagFlow.API.DTOs.Targets;
using FlagFlow.API.Enums;

namespace FlagFlow.API.DTOs.Features;

public sealed record FeatureConfigurationResponse(
    int Id,
    int EnvironmentId,
    string EnvironmentName,
    bool IsEnabled,
    byte RolloutPercentage,
    RolloutType RolloutType,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc,
    IReadOnlyList<FeatureTargetResponse> Targets
);