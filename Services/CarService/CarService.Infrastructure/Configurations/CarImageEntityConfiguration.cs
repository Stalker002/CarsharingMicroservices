using CarService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Constants;

namespace CarService.Infrastructure.Configurations;

public class CarImageEntityConfiguration : IEntityTypeConfiguration<CarImageEntity>
{
    public void Configure(EntityTypeBuilder<CarImageEntity> builder)
    {
        builder.ToTable("cars");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CarId).IsRequired();
        
        builder.Property(x => x.FileId).IsRequired();
        
        builder.Property(x => x.Type).IsRequired();

        builder.Property(x => x.SortOrder)
            .IsRequired();
        
        builder.Property(x => x.CreatedAt).IsRequired();
    }
}