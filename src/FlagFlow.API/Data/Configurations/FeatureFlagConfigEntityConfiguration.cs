using FlagFlow.API.Entities;
using FlagFlow.API.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlagFlow.API.Data.Configurations;

public sealed class FeatureFlagConfigEntityConfiguration
    : IEntityTypeConfiguration<FeatureFlagConfiguration>
{
    public void Configure(
        EntityTypeBuilder<FeatureFlagConfiguration> builder)
    {
        builder.ToTable("FeatureFlagConfigurations", table =>
        {
            table.HasCheckConstraint(
                "CK_FeatureFlagConfigurations_RolloutPercentage",
                "[RolloutPercentage] BETWEEN 0 AND 100");

            table.HasCheckConstraint(
                "CK_FeatureFlagConfigurations_RolloutType",
                "[RolloutType] IN (1, 2)");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.IsEnabled)
            .HasDefaultValue(false);

        builder.Property(x => x.RolloutPercentage)
            .HasColumnType("tinyint")
            .HasDefaultValue((byte)0);

        builder.Property(x => x.RolloutType)
            .HasConversion<byte>()
            .HasColumnType("tinyint")
            .HasDefaultValue(RolloutType.Tenant);

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(x => x.UpdatedAtUtc)
            .HasColumnType("datetime2");

        builder.HasIndex(x => new
        {
            x.FeatureFlagId,
            x.EnvironmentId
        })
        .IsUnique()
        .HasDatabaseName(
            "UX_FeatureFlagConfigurations_Flag_Environment");

        builder.HasOne(x => x.FeatureFlag)
            .WithMany(x => x.Configurations)
            .HasForeignKey(x => x.FeatureFlagId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Environment)
            .WithMany(x => x.Configurations)
            .HasForeignKey(x => x.EnvironmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}