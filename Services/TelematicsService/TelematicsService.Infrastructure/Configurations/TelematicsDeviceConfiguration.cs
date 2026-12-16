using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TelematicsService.Domain.Entities;

namespace TelematicsService.Infrastructure.Configurations;

public class TelematicsDeviceConfiguration : IEntityTypeConfiguration<TelematicsDevice>
{
    public void Configure(EntityTypeBuilder<TelematicsDevice> builder)
    {
        builder.ToTable("TelematicsDevices");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.DeviceKeyHash)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasMaxLength(128);

        builder.Property(x => x.Protocol)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(x => x.DeviceKeyHash).IsUnique();
        builder.HasIndex(x => x.CarId).IsUnique().HasFilter("\"CarId\" IS NOT NULL");
    }
}
