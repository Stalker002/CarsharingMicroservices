using CarService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarService.Infrastructure;

public class SystemDbContext(DbContextOptions<SystemDbContext> options) : DbContext(options)
{
    public DbSet<CarAvailabilityEntity> CarAvailability { get; set; }
    public DbSet<CarDamageReportEntity> CarDamageReports { get; set; }
    public DbSet<CarEntity> Cars { get; set; }
    public DbSet<CarImageEntity> CarImages { get; set; }
    public DbSet<CarLocationSnapshotEntity> CarLocationSnapshots { get; set; }
    public DbSet<CategoryEntity> Categories { get; set; }
    public DbSet<FuelLevelSnapshotEntity> FuelLevelSnapshots { get; set; }
    public DbSet<GeoZoneEntity> GeoZones { get; set; }
    public DbSet<SpecificationCarEntity> SpecificationCars { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SystemDbContext).Assembly);
    }
}