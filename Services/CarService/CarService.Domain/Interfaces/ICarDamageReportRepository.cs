using CarService.Domain.Entities;
using Shared.Abstraction;
using Shared.Enums;

namespace CarService.Domain.Interfaces;

public interface ICarDamageReportRepository : IRepository<CarDamageReportEntity>
{
    Task<CarDamageReportEntity?> GetByCarIdAsync(
        Guid carId, 
        CancellationToken cancellationToken);

    Task<CarDamageReportEntity?> GetByTripIdAsync(
        Guid tripId, 
        CancellationToken cancellationToken);

    Task<CarDamageReportEntity?> GetByStatusAsync(
        CarDamageReportStatusEnum status, 
        CancellationToken cancellationToken);
}