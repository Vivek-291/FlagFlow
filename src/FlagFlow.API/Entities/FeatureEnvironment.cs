namespace FlagFlow.API.Entities;

public sealed class FeatureEnvironment
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public ICollection<FeatureFlagConfiguration> Configurations
    { get; set; } = new List<FeatureFlagConfiguration>();

    public ICollection<SdkKey> SdkKeys
    { get; set; } = new List<SdkKey>();
}