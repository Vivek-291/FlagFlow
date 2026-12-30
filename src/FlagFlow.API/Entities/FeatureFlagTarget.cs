using FlagFlow.API.Enums;

namespace FlagFlow.API.Entities;

public sealed class FeatureFlagTarget
{
    public int Id { get; set; }

    public int ConfigurationId { get; set; }

    public TargetType TargetType { get; set; }

    public required string TenantId { get; set; }

    public string? UserId { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public FeatureFlagConfiguration Configuration
    { get; set; } = null!;
}