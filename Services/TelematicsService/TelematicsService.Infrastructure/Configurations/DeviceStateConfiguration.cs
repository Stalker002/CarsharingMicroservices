using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TelematicsService.Domain.Entities;

namespace TelematicsService.Infrastructure.Configurations;

public class DeviceStateConfiguration : IEntityTypeConfiguration<DeviceState>
{
    public void Configure(EntityTypeBuilder<DeviceState> builder)
    {
        builder.ToTable("DeviceStates");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.LastSpeedKmh).HasPrecision(8, 2);

        builder.HasIndex(x => x.DeviceId).IsUnique();
        builder.HasIndex(x => x.CarId).IsUnique().HasFilter("\"CarId\" IS NOT NULL");
    }
}
