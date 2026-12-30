using FlagFlow.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlagFlow.API.Data.Configurations;

public sealed class SdkKeyEntityConfiguration
    : IEntityTypeConfiguration<SdkKey>
{
    public void Configure(EntityTypeBuilder<SdkKey> builder)
    {
        builder.ToTable("SdkKeys");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.KeyHash)
            .IsRequired()
            .HasColumnType("binary(32)");

        builder.Property(x => x.KeyPrefix)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true)
            .HasSentinel(true);

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(x => x.KeyHash)
            .IsUnique()
            .HasDatabaseName("UX_SdkKeys_KeyHash");

        builder.HasOne(x => x.Environment)
            .WithMany(x => x.SdkKeys)
            .HasForeignKey(x => x.EnvironmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}