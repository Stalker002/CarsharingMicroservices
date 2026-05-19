using CarService.Domain.Entities;
using CarService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace CarService.Infrastructure.Repositories;

public sealed class CarDamageReportRepository(SystemDbContext dbContext) 
    : BaseRepository<CarDamageReportEntity>(dbContext), ICarDamageReportRepository
{
    public async Task<CarDamageReportEntity?> GetByCarIdAsync(
        Guid carId, 
        CancellationToken cancellationToken)
    {
        return await Context.CarDamageReports
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CarId == carId, cancellationToken);
    }
    
    public async Task<CarDamageReportEntity?> GetByTripIdAsync(
        Guid tripId, 
        CancellationToken cancellationToken)
    {
        return await Context.CarDamageReports
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.TripId == tripId, cancellationToken);
    }
    
    public async Task<CarDamageReportEntity?> GetByStatusAsync(
        CarDamageReportStatusEnum status, 
        CancellationToken cancellationToken)
    {
        return await Context.CarDamageReports
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Status == status, cancellationToken);
    }
}