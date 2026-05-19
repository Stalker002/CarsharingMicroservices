using CarService.Domain.Entities;
using Shared.Abstraction;

namespace CarService.Domain.Interfaces;

public interface ICarAvailabilityRepository : IRepository<CarAvailabilityEntity>
{
    Task<CarAvailabilityEntity?> GetByCarIdAsync(
        Guid carId, 
        CancellationToken cancellationToken);
}