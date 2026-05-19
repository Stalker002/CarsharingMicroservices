using CarService.Domain.Entities;
using CarService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CarService.Infrastructure.Repositories;

public sealed class SpecificationCarRepository(SystemDbContext dbContext) 
    : BaseRepository<SpecificationCarEntity>(dbContext), ISpecificationCarRepository
{
   
}