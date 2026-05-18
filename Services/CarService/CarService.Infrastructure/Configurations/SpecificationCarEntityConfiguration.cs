using CarService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Constants;

namespace CarService.Infrastructure.Configurations;

public class SpecificationCarEntityConfiguration : IEntityTypeConfiguration<SpecificationCarEntity>
{
    public void Configure(EntityTypeBuilder<SpecificationCarEntity> builder)
    {
        builder.ToTable("cars");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Brand)
            .HasMaxLength(SpecificationCarConstants.BrandLength)
            .IsRequired();
        
        builder.Property(x => x.Model)
            .HasMaxLength(SpecificationCarConstants.ModelLength)
            .IsRequired();
        
        builder.Property(x => x.Year)
            .HasMaxLength(SpecificationCarConstants.YearLength)
            .IsRequired();
        
        builder.Property(x => x.Color)
            .HasMaxLength(SpecificationCarConstants.ColorLength)
            .IsRequired();
        
        builder.Property(x => x.FuelType).IsRequired();
        
        builder.Property(x => x.Seats)
            .HasMaxLength(SpecificationCarConstants.Seats)
            .IsRequired();
        
        builder.Property(x => x.EnginePowerHp)
            .HasMaxLength(SpecificationCarConstants.EnginePowerHpELength)
            .IsRequired();
        
        builder.Property(x => x.Description)
            .HasMaxLength(SpecificationCarConstants.DescriptionLength)
            .IsRequired();

        builder.HasMany<CarEntity>()
            .WithOne()
            .HasForeignKey(s => s.SpecificationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}