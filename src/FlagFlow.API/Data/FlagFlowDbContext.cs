using Microsoft.EntityFrameworkCore;

namespace FlagFlow.API.Data;

public sealed class FlagFlowDbContext : DbContext
{
    public FlagFlowDbContext(
        DbContextOptions<FlagFlowDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(FlagFlowDbContext).Assembly);
    }
}