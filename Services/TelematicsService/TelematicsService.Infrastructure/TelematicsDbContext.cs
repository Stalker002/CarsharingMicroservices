using Microsoft.EntityFrameworkCore;
using TelematicsService.Domain.Entities;

namespace TelematicsService.Infrastructure;

public class TelematicsDbContext(DbContextOptions<TelematicsDbContext> options) : DbContext(options)
{
    public DbSet<TelematicsDevice> TelematicsDevices { get; set; }
    public DbSet<TelemetryPacket> TelemetryPackets { get; set; }
    public DbSet<DeviceState> DeviceStates { get; set; }
    public DbSet<DeviceCommand> DeviceCommands { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TelematicsDbContext).Assembly);
    }
}
