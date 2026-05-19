using CarService.Domain.Entities;
using Shared.Abstraction;
using Shared.Enums;

namespace CarService.Domain.Interfaces;

public interface ICarRepository : IRepository<CarEntity>
{
    Task<CarEntity?> GetByStatusAsync(
        CarStatusEnum status, 
        CancellationToken cancellationToken);
}