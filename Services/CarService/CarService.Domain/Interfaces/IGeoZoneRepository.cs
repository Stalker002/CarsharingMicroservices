using CarService.Domain.Entities;
using Shared.Abstraction;
using Shared.Enums;

namespace CarService.Domain.Interfaces;

public interface IGeoZoneRepository : IRepository<GeoZoneEntity>
{
    Task<GeoZoneEntity?> GetByTypeAsync(
        GeoZoneTypeEnum type, 
        CancellationToken cancellationToken);
}