using FlagFlow.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlagFlow.API.Data;

public sealed class FlagFlowDbContext : DbContext
{
    public FlagFlowDbContext(
        DbContextOptions<FlagFlowDbContext> options)
        : base(options)
    {
    }

    public DbSet<FeatureFlag> FeatureFlags
        => Set<FeatureFlag>();

    public DbSet<FeatureEnvironment> Environments
        => Set<FeatureEnvironment>();

    public DbSet<FeatureFlagConfiguration> FeatureFlagConfigurations
        => Set<FeatureFlagConfiguration>();

    public DbSet<FeatureFlagTarget> FeatureFlagTargets
        => Set<FeatureFlagTarget>();

    public DbSet<SdkKey> SdkKeys
        => Set<SdkKey>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(FlagFlowDbContext).Assembly);
    }
}