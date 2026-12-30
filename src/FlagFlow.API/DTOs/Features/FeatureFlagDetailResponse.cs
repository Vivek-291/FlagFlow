namespace FlagFlow.API.DTOs.Features;

public sealed record FeatureFlagDetailResponse(
    int Id,
    string Key,
    string Name,
    string? Description,
    bool IsEnabled,
    bool IsArchived,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc,
    IReadOnlyList<FeatureConfigurationResponse> Configurations
);