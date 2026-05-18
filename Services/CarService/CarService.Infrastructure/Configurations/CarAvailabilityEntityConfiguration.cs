using CarService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Constants;

namespace CarService.Infrastructure.Configurations;

public class CarAvailabilityEntityConfiguration : IEntityTypeConfiguration<CarAvailabilityEntity>
{
    public void Configure(EntityTypeBuilder<CarAvailabilityEntity> builder)
    {
        builder.ToTable("car_availability");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CarId).IsRequired();
        
        builder.Property(x => x.IsAvailable).IsRequired();

        builder.Property(x => x.Reason)
            .HasMaxLength(CarAvailabilityConstants.Reason)
            .IsRequired(false);
        
        builder.Property(x => x.ReservedByBookingId).IsRequired();
        
        builder.Property(x => x.CurrentTripId).IsRequired();
        
        builder.Property(x => x.CurrentTripId).IsRequired();
        
        builder.Property(x => x.UpdatedAt).IsRequired(false);

        builder.HasIndex(x => x.ReservedByBookingId).IsUnique();
        builder.HasIndex(x => x.CurrentTripId).IsUnique();
    }
}