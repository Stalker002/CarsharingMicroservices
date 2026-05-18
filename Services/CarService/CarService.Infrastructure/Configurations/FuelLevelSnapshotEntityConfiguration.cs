using CarService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Constants;

namespace CarService.Infrastructure.Configurations;

public class FuelLevelSnapshotEntityConfiguration : IEntityTypeConfiguration<FuelLevelSnapshotEntity>
{
    public void Configure(EntityTypeBuilder<FuelLevelSnapshotEntity> builder)
    {
        builder.ToTable("cars");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CarId).IsRequired();
        
        builder.Property(x => x.Unit).IsRequired();

        builder.Property(x => x.FuelLevel)
            .HasMaxLength(FuelLevelSnapshotConstants.FuelLevelLength)
            .IsRequired();
        
        builder.Property(x => x.Source).IsRequired();
        
        builder.Property(x => x.RecordedAt).IsRequired();
        
        builder.Property(x => x.ReceivedAt).IsRequired();
    }
}