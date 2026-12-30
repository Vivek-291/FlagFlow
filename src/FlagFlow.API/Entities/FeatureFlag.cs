namespace FlagFlow.API.Entities;

public sealed class FeatureFlag
{
    public int Id { get; set; }

    public required string Key { get; set; }

    public required string Name { get; set; }

    public string? Description { get; set; }

    public bool IsEnabled { get; set; }

    public bool IsArchived { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public ICollection<FeatureFlagConfiguration> Configurations
    { get; set; } = new List<FeatureFlagConfiguration>();
}