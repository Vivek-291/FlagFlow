using FlagFlow.API.Data;
using FlagFlow.API.DTOs.Environments;
using FlagFlow.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FlagFlow.API.Services;

public sealed class EnvironmentService : IEnvironmentService
{
    private readonly FlagFlowDbContext _dbContext;

    public EnvironmentService(
        FlagFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<EnvironmentResponse>>
        GetAllAsync(
            CancellationToken cancellationToken = default)
    {
        return await _dbContext.Environments
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Select(x => new EnvironmentResponse(
                x.Id,
                x.Name))
            .ToListAsync(cancellationToken);
    }
}