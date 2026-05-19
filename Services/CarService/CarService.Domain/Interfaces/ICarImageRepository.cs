using CarService.Domain.Entities;
using Shared.Abstraction;
using Shared.Enums;

namespace CarService.Domain.Interfaces;

public interface ICarImageRepository : IRepository<CarImageEntity>
{
    Task<CarImageEntity?> GetByCarIdAsync(
        Guid carId, 
        CancellationToken cancellationToken);

    Task<CarImageEntity?> GetByFileIdAsync(
        Guid fileId, 
        CancellationToken cancellationToken);

    Task<CarImageEntity?> GetByTypeAsync(
        CarImageTypeEnum type, 
        CancellationToken cancellationToken);
}