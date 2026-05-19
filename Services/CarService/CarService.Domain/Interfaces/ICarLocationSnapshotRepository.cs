using CarService.Domain.Entities;
using Shared.Abstraction;

namespace CarService.Domain.Interfaces;

public interface ICarLocationSnapshotRepository : IRepository<CarLocationSnapshotEntity>
{
    Task<CarLocationSnapshotEntity?> GetByCarIdAsync(
        Guid carId,
        CancellationToken cancellationToken);
}