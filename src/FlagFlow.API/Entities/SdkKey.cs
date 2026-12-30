namespace FlagFlow.API.Entities;

public sealed class SdkKey
{
    public int Id { get; set; }

    public int EnvironmentId { get; set; }

    public required byte[] KeyHash { get; set; }

    public required string KeyPrefix { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; }

    public FeatureEnvironment Environment
    { get; set; } = null!;
}