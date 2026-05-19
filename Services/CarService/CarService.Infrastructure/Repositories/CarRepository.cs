using CarService.Domain.Entities;
using CarService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace CarService.Infrastructure.Repositories;

public sealed class CarRepository(SystemDbContext dbContext) 
    : BaseRepository<CarEntity>(dbContext), ICarRepository
{
    public async Task<CarEntity?> GetByStatusAsync(
        CarStatusEnum status, 
        CancellationToken cancellationToken)
    {
        return await Context.Cars
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Status == status, cancellationToken);
    }
}