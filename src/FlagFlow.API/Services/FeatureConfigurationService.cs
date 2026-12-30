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

public sealed class FeatureConfigurationService
    : IFeatureConfigurationService
{
    private readonly FlagFlowDbContext _dbContext;

    public FeatureConfigurationService(
        FlagFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<FeatureConfigurationResponse> UpdateAsync(
        int featureId,
        int environmentId,
        UpdateFeatureConfigurationRequest request,
        CancellationToken cancellationToken = default)
    {
        var configuration = await GetConfigurationAsync(
            featureId,
            environmentId,
            cancellationToken);

        configuration.IsEnabled = request.IsEnabled!.Value;

        configuration.RolloutPercentage =
            (byte)request.RolloutPercentage!.Value;

        configuration.RolloutType =
            request.RolloutType!.Value;

        configuration.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(
            cancellationToken);

        return await GetConfigurationResponseAsync(
            configuration.Id,
            cancellationToken);
    }

    public async Task<FeatureTargetResponse> AddTargetAsync(
        int featureId,
        int environmentId,
        CreateFeatureTargetRequest request,
        CancellationToken cancellationToken = default)
    {
        var configuration = await GetConfigurationAsync(
            featureId,
            environmentId,
            cancellationToken);

        var targetType = request.TargetType!.Value;

        var tenantId = request.TenantId.Trim();

        var userId = targetType == TargetType.User
            ? request.UserId!.Trim()
            : null;

        var targetExists = await _dbContext.FeatureFlagTargets
            .AnyAsync(
                x => x.ConfigurationId == configuration.Id
                    && x.TargetType == targetType
                    && x.TenantId == tenantId
                    && x.UserId == userId,
                cancellationToken);

        if (targetExists)
        {
            throw new ConflictException(
                "The specified target already exists.");
        }

        var target = new FeatureFlagTarget
        {
            ConfigurationId = configuration.Id,
            TargetType = targetType,
            TenantId = tenantId,
            UserId = userId
        };

        _dbContext.FeatureFlagTargets.Add(target);

        configuration.UpdatedAtUtc = DateTime.UtcNow;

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
                "The specified target already exists.",
                ex);
        }

        return new FeatureTargetResponse(
            target.Id,
            target.TargetType,
            target.TenantId,
            target.UserId,
            target.CreatedAtUtc);
    }

    public async Task RemoveTargetAsync(
        int featureId,
        int environmentId,
        int targetId,
        CancellationToken cancellationToken = default)
    {
        var configuration = await GetConfigurationAsync(
            featureId,
            environmentId,
            cancellationToken);

        var target = await _dbContext.FeatureFlagTargets
            .SingleOrDefaultAsync(
                x => x.Id == targetId
                    && x.ConfigurationId == configuration.Id,
                cancellationToken);

        if (target is null)
        {
            throw new NotFoundException(
                $"Target with ID '{targetId}' was not found.");
        }

        _dbContext.FeatureFlagTargets.Remove(target);

        configuration.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(
            cancellationToken);
    }

    private async Task<FeatureFlagConfiguration>
        GetConfigurationAsync(
            int featureId,
            int environmentId,
            CancellationToken cancellationToken)
    {
        var configuration =
            await _dbContext.FeatureFlagConfigurations
                .SingleOrDefaultAsync(
                    x => x.FeatureFlagId == featureId
                        && x.EnvironmentId == environmentId
                        && !x.FeatureFlag.IsArchived,
                    cancellationToken);

        return configuration ?? throw new NotFoundException(
            $"Active feature configuration was not found " +
            $"for feature '{featureId}' " +
            $"and environment '{environmentId}'.");
    }

    private async Task<FeatureConfigurationResponse>
        GetConfigurationResponseAsync(
            int configurationId,
            CancellationToken cancellationToken)
    {
        var configuration =
            await _dbContext.FeatureFlagConfigurations
                .AsNoTracking()
                .Where(x => x.Id == configurationId)
                .Select(x => new FeatureConfigurationResponse(
                    x.Id,
                    x.EnvironmentId,
                    x.Environment.Name,
                    x.IsEnabled,
                    x.RolloutPercentage,
                    x.RolloutType,
                    x.CreatedAtUtc,
                    x.UpdatedAtUtc,
                    x.Targets
                        .OrderBy(t => t.Id)
                        .Select(t => new FeatureTargetResponse(
                            t.Id,
                            t.TargetType,
                            t.TenantId,
                            t.UserId,
                            t.CreatedAtUtc))
                        .ToList()))
                .SingleOrDefaultAsync(cancellationToken);

        return configuration ?? throw new NotFoundException(
            "Feature configuration was not found.");
    }
}