using CarService.Domain.Entities;
using CarService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CarService.Infrastructure.Repositories;

public sealed class FuelLevelSnapshotRepository(SystemDbContext dbContext) 
    : BaseRepository<FuelLevelSnapshotEntity>(dbContext), IFuelLevelSnapshotRepository
{
    public async Task<FuelLevelSnapshotEntity?> GetByCarIdAsync(
        Guid carId, 
        CancellationToken cancellationToken)
    {
        return await Context.FuelLevelSnapshots
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CarId == carId, cancellationToken);
    }
}