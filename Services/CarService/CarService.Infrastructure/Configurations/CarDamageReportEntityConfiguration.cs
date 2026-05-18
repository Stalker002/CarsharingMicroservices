using CarService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Constants;

namespace CarService.Infrastructure.Configurations;

public class CarDamageReportEntityConfiguration : IEntityTypeConfiguration<CarDamageReportEntity>
{
    public void Configure(EntityTypeBuilder<CarDamageReportEntity> builder)
    {
        builder.ToTable("car_damage_report");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CarId).IsRequired();
        
        builder.Property(x => x.TripId).IsRequired(false);
        
        builder.Property(x => x.ReportedByClientId).IsRequired(false);

        builder.Property(x => x.Description)
            .HasMaxLength(CarConstants.VinLength)
            .IsRequired();
        
        builder.Property(x => x.Severity).IsRequired();
        
        builder.Property(x => x.Status).IsRequired();
        
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasIndex(x => x.TripId).IsUnique();
    }
}