using CarService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Constants;

namespace CarService.Infrastructure.Configurations;

public class CarLocationSnapshotEntityConfiguration : IEntityTypeConfiguration<CarLocationSnapshotEntity>
{
    public void Configure(EntityTypeBuilder<CarLocationSnapshotEntity> builder)
    {
        builder.ToTable("cars");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CarId).IsRequired();
        
        builder.Property(x => x.Location)
            .HasMaxLength(CarLocationSnapshotConstants.LocationLength)
            .HasColumnType("geometry(Point, 4326)")
            .IsRequired();
        
        builder.Property(x => x.SpeedKmh)
            .HasMaxLength(CarLocationSnapshotConstants.SpeedKmhLength)
            .IsRequired(false);
        
        builder.Property(x => x.Source).IsRequired();
        
        builder.Property(x => x.RecordedAt).IsRequired();
        
        builder.Property(x => x.ReceivedAt).IsRequired();
    }
}