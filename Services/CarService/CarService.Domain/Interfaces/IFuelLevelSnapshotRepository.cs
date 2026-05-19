using CarService.Domain.Entities;
using Shared.Abstraction;

namespace CarService.Domain.Interfaces;

public interface IFuelLevelSnapshotRepository : IRepository<FuelLevelSnapshotEntity>
{
    Task<FuelLevelSnapshotEntity?> GetByCarIdAsync(
        Guid carId, 
        CancellationToken cancellationToken);
}