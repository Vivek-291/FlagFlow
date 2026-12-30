using FlagFlow.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlagFlow.API.Data.Configurations;

public sealed class FeatureEnvironmentEntityConfiguration
    : IEntityTypeConfiguration<FeatureEnvironment>
{
    public void Configure(
        EntityTypeBuilder<FeatureEnvironment> builder)
    {
        builder.ToTable("Environments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(x => x.Name)
            .IsUnique()
            .HasDatabaseName("UX_Environments_Name");

        var seedDate = new DateTime(
            2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new FeatureEnvironment
            {
                Id = 1,
                Name = "Development",
                CreatedAtUtc = seedDate
            },
            new FeatureEnvironment
            {
                Id = 2,
                Name = "QA",
                CreatedAtUtc = seedDate
            },
            new FeatureEnvironment
            {
                Id = 3,
                Name = "Production",
                CreatedAtUtc = seedDate
            }
        );
    }
}