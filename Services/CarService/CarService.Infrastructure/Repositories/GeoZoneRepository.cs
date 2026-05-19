using CarService.Domain.Entities;
using CarService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace CarService.Infrastructure.Repositories;

public sealed class GeoZoneRepository(SystemDbContext dbContext) 
    : BaseRepository<GeoZoneEntity>(dbContext), IGeoZoneRepository
{
    public async Task<GeoZoneEntity?> GetByTypeAsync(
        GeoZoneTypeEnum type, 
        CancellationToken cancellationToken)
    {
        return await Context.GeoZones
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Type == type, cancellationToken);
    }
}