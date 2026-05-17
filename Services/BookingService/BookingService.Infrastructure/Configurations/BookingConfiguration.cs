using BookingService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingService.Infrastructure.Configurations;

public sealed class BookingConfiguration : IEntityTypeConfiguration<BookingEntity>
{
    public void Configure(EntityTypeBuilder<BookingEntity> builder)
    {
        builder.ToTable("bookings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ClientId).IsRequired();
        
        builder.Property(x => x.CarId).IsRequired();
        
        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();
        
        builder.Property(x => x.StartTime).IsRequired();
        
        builder.Property(x => x.EndTime);
        
        builder.Property(x => x.ExpiresTime).IsRequired();
        
        builder.Property(x => x.CancellationReasonId);

        builder.Property(x => x.CreatedAt).IsRequired();
        
        builder.Property(x => x.UpdatedAt).IsRequired();

        builder.HasIndex(x => x.CarId);
        builder.HasIndex(x => x.ClientId);
        builder.HasIndex(x => x.CancellationReasonId);
        
        builder.HasMany<BookingEntity>()
            .WithOne()
            .HasForeignKey(n => n.EcosystemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany<ReminderEntity>()
            .WithOne()
            .HasForeignKey(n => n.EcosystemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany<MaintenanceLogEntity>()
            .WithOne()
            .HasForeignKey(n => n.EcosystemId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}