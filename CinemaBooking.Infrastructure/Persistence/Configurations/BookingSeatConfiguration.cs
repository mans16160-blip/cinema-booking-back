using CinemaBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.Persistence.Configurations;

public class BookingSeatConfiguration : IEntityTypeConfiguration<BookingSeat>
{
    public void Configure(EntityTypeBuilder<BookingSeat> builder)
    {
        builder.ToTable("BookingSeat");
        builder.HasKey(bs => bs.Id);

        builder.Property(bs => bs.Price).HasColumnName("price").HasColumnType("decimal(6,2)").IsRequired();
        builder.Property(bs => bs.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(20).IsRequired();
        
        builder.Property(bs => bs.BookingId).HasColumnName("booking_id");
        builder.Property(bs => bs.ScreeningId).HasColumnName("screening_id");
        
        builder.Property(bs => bs.SeatId).HasColumnName("seat_id");
        builder.HasOne(bs => bs.Booking)
            .WithMany(b => b.BookingSeats)
            .HasForeignKey(bs => bs.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(bs => bs.Screening)
            .WithMany(s => s.BookingSeats)
            .HasForeignKey(bs => bs.ScreeningId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(bs => bs.Seat)
            .WithMany(s => s.BookingSeats)
            .HasForeignKey(bs => bs.SeatId)
            .OnDelete(DeleteBehavior.Restrict);

        // Shadow generated column (DB-computed, see schema.sql) used purely
        // to enforce "one active seat per screening" at the database level.
        builder.Property<int?>("active_seat_lock")
            .HasColumnName("active_seat_lock")
            .ValueGeneratedOnAddOrUpdate();

        builder.HasIndex("ScreeningId", "active_seat_lock")
            .IsUnique()
            .HasDatabaseName("uq_active_seat_per_screening");
    }
}
