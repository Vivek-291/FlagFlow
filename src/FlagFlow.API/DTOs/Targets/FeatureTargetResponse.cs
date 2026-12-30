using FlagFlow.API.Enums;

namespace FlagFlow.API.DTOs.Targets;

public sealed record FeatureTargetResponse(
    int Id,
    TargetType TargetType,
    string TenantId,
    string? UserId,
    DateTime CreatedAtUtc
);