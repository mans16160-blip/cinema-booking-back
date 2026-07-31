using CinemaBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.Persistence.Configurations;

public class SeatConfiguration : IEntityTypeConfiguration<Seat>
{
    public void Configure(EntityTypeBuilder<Seat> builder)
    {
        builder.ToTable("Seat");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.RowLabel).HasColumnName("row_label").HasMaxLength(5).IsRequired();
        builder.Property(s => s.SeatNumber).HasColumnName("seat_number").IsRequired();
        builder.Property(s => s.SeatType).HasColumnName("seat_type").HasConversion<string>().HasMaxLength(20).IsRequired();
        
        builder.Property(s => s.SalonId).HasColumnName("salon_id");
        
        builder.HasOne(s => s.Salon)
            .WithMany(sal => sal.Seats)
            .HasForeignKey(s => s.SalonId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => new { s.SalonId, s.RowLabel, s.SeatNumber })
            .IsUnique()
            .HasDatabaseName("uq_seat_position");
    }
}
