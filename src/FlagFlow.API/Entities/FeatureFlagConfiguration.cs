using FlagFlow.API.Enums;

namespace FlagFlow.API.Entities;

public sealed class FeatureFlagConfiguration
{
    public int Id { get; set; }

    public int FeatureFlagId { get; set; }

    public int EnvironmentId { get; set; }

    public bool IsEnabled { get; set; }

    public byte RolloutPercentage { get; set; }

    public RolloutType RolloutType { get; set; }
        = RolloutType.Tenant;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public FeatureFlag FeatureFlag { get; set; } = null!;

    public FeatureEnvironment Environment { get; set; } = null!;

    public ICollection<FeatureFlagTarget> Targets
    { get; set; } = new List<FeatureFlagTarget>();
}