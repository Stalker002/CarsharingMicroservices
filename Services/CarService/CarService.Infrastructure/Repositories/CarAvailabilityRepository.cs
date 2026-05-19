using CarService.Domain.Entities;
using CarService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CarService.Infrastructure.Repositories;

public sealed class CarAvailabilityRepository(SystemDbContext dbContext) 
    : BaseRepository<CarAvailabilityEntity>(dbContext), ICarAvailabilityRepository
{
    public async Task<CarAvailabilityEntity?> GetByCarIdAsync(
        Guid carId, 
        CancellationToken cancellationToken)
    {
        return await Context.CarAvailability
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CarId == carId, cancellationToken);
    }
}