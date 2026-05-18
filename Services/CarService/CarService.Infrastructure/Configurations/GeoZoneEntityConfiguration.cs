using CarService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Constants;

namespace CarService.Infrastructure.Configurations;

public class GeoZoneEntityConfiguration : IEntityTypeConfiguration<GeoZoneEntity>
{
    public void Configure(EntityTypeBuilder<GeoZoneEntity> builder)
    {
        builder.ToTable("cars");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Name)
            .HasMaxLength(GeoZoneConstants.NameLength)
            .IsRequired();
        
        builder.Property(x => x.Type).IsRequired();
        
        builder.Property(x => x.Area)
            .HasColumnType("geometry(Polygon, 4326)")
            .IsRequired();
        
        builder.Property(x => x.IsActive).IsRequired();
        
        builder.Property(x => x.CreatedAt).IsRequired();
    }
}