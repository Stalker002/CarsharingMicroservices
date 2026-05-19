using CarService.Domain.Entities;
using CarService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CarService.Infrastructure.Repositories;

public sealed class CarLocationSnapshotRepository(SystemDbContext dbContext)
    : BaseRepository<CarLocationSnapshotEntity>(dbContext), ICarLocationSnapshotRepository
{
    public async Task<CarLocationSnapshotEntity?> GetByCarIdAsync(
        Guid carId,
        CancellationToken cancellationToken)
    {
        return await Context.CarLocationSnapshots
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CarId == carId, cancellationToken);
    }
}