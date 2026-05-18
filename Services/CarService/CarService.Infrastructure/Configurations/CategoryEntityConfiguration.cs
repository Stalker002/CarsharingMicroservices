using CarService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Constants;

namespace CarService.Infrastructure.Configurations;

public class CategoryEntityConfiguration : IEntityTypeConfiguration<CategoryEntity>
{
    public void Configure(EntityTypeBuilder<CategoryEntity> builder)
    {
        builder.ToTable("cars");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasMaxLength(CategoryConstants.NameLength)
            .IsRequired();
        
        builder.Property(x => x.Description)
            .HasMaxLength(CategoryConstants.DescriptionLength)
            .IsRequired(false);
        
        builder.Property(x => x.SortOrder)
            .IsRequired();
        
        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.HasMany<CarEntity>()
            .WithOne()
            .HasForeignKey(s => s.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}