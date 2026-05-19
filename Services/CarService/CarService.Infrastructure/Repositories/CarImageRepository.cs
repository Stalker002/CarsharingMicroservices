using CarService.Domain.Entities;
using CarService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace CarService.Infrastructure.Repositories;

public sealed class CarImageRepository(SystemDbContext dbContext) 
    : BaseRepository<CarImageEntity>(dbContext), ICarImageRepository
{
    public async Task<CarImageEntity?> GetByCarIdAsync(
        Guid carId, 
        CancellationToken cancellationToken)
    {
        return await Context.CarImages
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CarId == carId, cancellationToken);
    }
    
    public async Task<CarImageEntity?> GetByFileIdAsync(
        Guid fileId, 
        CancellationToken cancellationToken)
    {
        return await Context.CarImages
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.FileId == fileId, cancellationToken);
    }
    
    public async Task<CarImageEntity?> GetByTypeAsync(
        CarImageTypeEnum type, 
        CancellationToken cancellationToken)
    {
        return await Context.CarImages
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Type == type, cancellationToken);
    }
}