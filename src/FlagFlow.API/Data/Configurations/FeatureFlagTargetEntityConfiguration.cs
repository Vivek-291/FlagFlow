using FlagFlow.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlagFlow.API.Data.Configurations;

public sealed class FeatureFlagTargetEntityConfiguration
    : IEntityTypeConfiguration<FeatureFlagTarget>
{
    public void Configure(
        EntityTypeBuilder<FeatureFlagTarget> builder)
    {
        builder.ToTable("FeatureFlagTargets", table =>
        {
            table.HasCheckConstraint(
                "CK_FeatureFlagTargets_TenantId",
                "LEN(LTRIM(RTRIM([TenantId]))) > 0");

            table.HasCheckConstraint(
                "CK_FeatureFlagTargets_TargetType",
                """
                (
                    [TargetType] = 1
                    AND [UserId] IS NULL
                )
                OR
                (
                    [TargetType] = 2
                    AND [UserId] IS NOT NULL
                    AND LEN(LTRIM(RTRIM([UserId]))) > 0
                )
                """);
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.TargetType)
            .HasConversion<byte>()
            .HasColumnType("tinyint")
            .IsRequired();

        builder.Property(x => x.TenantId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.UserId)
            .HasMaxLength(100);

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne(x => x.Configuration)
            .WithMany(x => x.Targets)
            .HasForeignKey(x => x.ConfigurationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new
        {
            x.ConfigurationId,
            x.TenantId
        })
        .IsUnique()
        .HasFilter("[TargetType] = 1")
        .HasDatabaseName(
            "UX_FeatureFlagTargets_Tenant");

        builder.HasIndex(x => new
        {
            x.ConfigurationId,
            x.TenantId,
            x.UserId
        })
        .IsUnique()
        .HasFilter("[TargetType] = 2")
        .HasDatabaseName(
            "UX_FeatureFlagTargets_User");
    }
}