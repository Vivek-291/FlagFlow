using FlagFlow.API.Data;
using Microsoft.EntityFrameworkCore;

namespace FlagFlow.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabaseServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration
            .GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured.");
        }

        services.AddDbContext<FlagFlowDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        return services;
    }
}