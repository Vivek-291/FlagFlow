using FlagFlow.API.Data;
using FlagFlow.API.DTOs.Features;
using FlagFlow.API.DTOs.Targets;
using FlagFlow.API.Entities;
using FlagFlow.API.Enums;
using FlagFlow.API.Exceptions;
using FlagFlow.API.Services.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FlagFlow.API.Services;

public sealed class FeatureFlagService : IFeatureFlagService
{
    private readonly FlagFlowDbContext _dbContext;

    public FeatureFlagService(FlagFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<FeatureFlagDetailResponse> CreateAsync(
        CreateFeatureFlagRequest request,
        CancellationToken cancellationToken = default)
    {
        var key = request.Key.Trim();

        var keyExists = await _dbContext.FeatureFlags
            .AnyAsync(
                x => x.Key == key,
                cancellationToken);

        if (keyExists)
        {
            throw new ConflictException(
                $"A feature with key '{key}' already exists.");
        }

        var environmentIds = await _dbContext.Environments
            .AsNoTracking()
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        var feature = new FeatureFlag
        {
            Key = key,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            IsEnabled = false,
            IsArchived = false
        };

        foreach (var environmentId in environmentIds)
        {
            feature.Configurations.Add(
                new FeatureFlagConfiguration
                {
                    EnvironmentId = environmentId,
                    IsEnabled = false,
                    RolloutPercentage = 0,
                    RolloutType = RolloutType.Tenant
                });
        }

        _dbContext.FeatureFlags.Add(feature);

        try
        {
            await _dbContext.SaveChangesAsync(
                cancellationToken);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException
            { Number: 2601 or 2627 })
        {
            throw new ConflictException(
                $"A feature with key '{key}' already exists.",
                ex);
        }

        return await GetByIdAsync(
            feature.Id,
            cancellationToken);
    }

    public async Task<IReadOnlyList<FeatureFlagResponse>>
        GetAllAsync(
            CancellationToken cancellationToken = default)
    {
        return await _dbContext.FeatureFlags
            .AsNoTracking()
            .Where(x => !x.IsArchived)
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Select(x => new FeatureFlagResponse(
                x.Id,
                x.Key,
                x.Name,
                x.Description,
                x.IsEnabled,
                x.IsArchived,
                x.CreatedAtUtc,
                x.UpdatedAtUtc))
            .ToListAsync(cancellationToken);
    }

    public async Task<FeatureFlagDetailResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var feature = await _dbContext.FeatureFlags
            .AsNoTracking()
            .Where(x => x.Id == id && !x.IsArchived)
            .Select(x => new FeatureFlagDetailResponse(
                x.Id,
                x.Key,
                x.Name,
                x.Description,
                x.IsEnabled,
                x.IsArchived,
                x.CreatedAtUtc,
                x.UpdatedAtUtc,
                x.Configurations
                    .OrderBy(c => c.EnvironmentId)
                    .Select(c => new FeatureConfigurationResponse(
                        c.Id,
                        c.EnvironmentId,
                        c.Environment.Name,
                        c.IsEnabled,
                        c.RolloutPercentage,
                        c.RolloutType,
                        c.CreatedAtUtc,
                        c.UpdatedAtUtc,
                        c.Targets
                            .OrderBy(t => t.Id)
                            .Select(t => new FeatureTargetResponse(
                                t.Id,
                                t.TargetType,
                                t.TenantId,
                                t.UserId,
                                t.CreatedAtUtc))
                            .ToList()))
                    .ToList()))
            .SingleOrDefaultAsync(cancellationToken);

        return feature ?? throw new NotFoundException(
            $"Feature with ID '{id}' was not found.");
    }

    public async Task<FeatureFlagDetailResponse> UpdateAsync(
        int id,
        UpdateFeatureFlagRequest request,
        CancellationToken cancellationToken = default)
    {
        var feature = await GetActiveFeatureAsync(
            id,
            cancellationToken);

        feature.Name = request.Name.Trim();
        feature.Description = request.Description?.Trim();
        feature.IsEnabled = request.IsEnabled!.Value;
        feature.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(
            cancellationToken);

        return await GetByIdAsync(
            id,
            cancellationToken);
    }

    public async Task ArchiveAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var feature = await GetActiveFeatureAsync(
            id,
            cancellationToken);

        feature.IsArchived = true;
        feature.IsEnabled = false;
        feature.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(
            cancellationToken);
    }

    private async Task<FeatureFlag> GetActiveFeatureAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var feature = await _dbContext.FeatureFlags
            .SingleOrDefaultAsync(
                x => x.Id == id && !x.IsArchived,
                cancellationToken);

        return feature ?? throw new NotFoundException(
            $"Feature with ID '{id}' was not found.");
    }
}