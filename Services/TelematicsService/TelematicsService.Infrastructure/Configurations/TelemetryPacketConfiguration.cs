using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TelematicsService.Domain.Entities;

namespace TelematicsService.Infrastructure.Configurations;

public class TelemetryPacketConfiguration : IEntityTypeConfiguration<TelemetryPacket>
{
    public void Configure(EntityTypeBuilder<TelemetryPacket> builder)
    {
        builder.ToTable("TelemetryPackets");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.GpsSpeedKmh).HasPrecision(8, 2);
        builder.Property(x => x.HeadingDegrees).HasPrecision(6, 2);
        builder.Property(x => x.AltitudeMeters).HasPrecision(10, 2);
        builder.Property(x => x.Hdop).HasPrecision(6, 2);
        builder.Property(x => x.BatteryVoltage).HasPrecision(8, 2);
        builder.Property(x => x.FuelLevelPercent).HasPrecision(5, 2);
        builder.Property(x => x.OdometerKm).HasPrecision(12, 2);
        builder.Property(x => x.CanSpeedKmh).HasPrecision(8, 2);
        builder.Property(x => x.RawPayloadJson).HasColumnType("jsonb").IsRequired();

        builder.HasIndex(x => x.DeviceId);
        builder.HasIndex(x => x.CarId);
        builder.HasIndex(x => x.ReceivedAtUtc);
    }
}
