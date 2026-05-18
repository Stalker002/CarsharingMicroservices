using CarService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Constants;

namespace CarService.Infrastructure.Configurations;

public class CarEntityConfiguration : IEntityTypeConfiguration<CarEntity>
{
    public void Configure(EntityTypeBuilder<CarEntity> builder)
    {
        builder.ToTable("cars");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CategoryId).IsRequired();
        
        builder.Property(x => x.SpecificationId).IsRequired();
        
        builder.Property(x => x.TariffId).IsRequired(false);
        
        builder.Property(x => x.TelematicsDeviceId).IsRequired(false);
        
        builder.Property(x => x.Status).IsRequired();

        builder.Property(x => x.Vin)
            .HasMaxLength(CarConstants.VinLength)
            .IsRequired();
        
        builder.Property(x => x.LicensePlate)
            .HasMaxLength(CarConstants.LicensePlateLength)
            .IsRequired();
        
        builder.Property(x => x.LocationText)
            .HasMaxLength(CarConstants.LocationTextLength)
            .IsRequired(false);
        
        builder.Property(x => x.Location)
            .HasMaxLength(CarConstants.LocationLength)
            .HasColumnType("geometry(Point, 4326)")
            .IsRequired(false);
        
        builder.Property(x => x.FuelLevel)
            .HasMaxLength(CarConstants.FuelLevelLength)
            .IsRequired();
        
        builder.Property(x => x.MileageKm)
            .HasMaxLength(CarConstants.MileageKmLength)
            .IsRequired(false);
        
        builder.Property(x => x.ImageFileId)
            .IsRequired(false);
        
        builder.Property(x => x.CreatedAt).IsRequired();
        
        builder.Property(x => x.UpdatedAt).IsRequired(false);

        builder.HasMany<CarAvailabilityEntity>()
            .WithOne()
            .HasForeignKey(s => s.CarId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany<CarDamageReportEntity>()
            .WithOne()
            .HasForeignKey(r => r.CarId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany<CarImageEntity>()
            .WithOne()
            .HasForeignKey(x => x.CarId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany<CarLocationSnapshotEntity>()
            .WithOne()
            .HasForeignKey(x => x.CarId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany<FuelLevelSnapshotEntity>()
            .WithOne()
            .HasForeignKey(x => x.CarId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.SpecificationId).IsUnique();
        builder.HasIndex(x => x.TelematicsDeviceId).IsUnique();
        builder.HasIndex(x => x.Vin).IsUnique();
        builder.HasIndex(x => x.LicensePlate).IsUnique();
    }
}