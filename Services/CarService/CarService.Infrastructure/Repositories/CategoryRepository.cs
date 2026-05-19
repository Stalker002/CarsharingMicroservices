using CarService.Domain.Entities;
using CarService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CarService.Infrastructure.Repositories;

public sealed class CategoryRepository(SystemDbContext dbContext) 
    : BaseRepository<CategoryEntity>(dbContext), ICategoryRepository
{
   
}