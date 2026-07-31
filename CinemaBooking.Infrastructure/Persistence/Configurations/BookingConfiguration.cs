using CinemaBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.Persistence.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Booking");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(b => b.TotalPrice).HasColumnName("total_price").HasColumnType("decimal(8,2)").IsRequired();
        builder.Property(b => b.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.Property(b => b.ExpiresAt).HasColumnName("expires_at");
        
        builder.Property(b => b.UserId).HasColumnName("user_id");
        builder.Property(b => b.ScreeningId).HasColumnName("screening_id");

        builder.HasOne(b => b.User)
            .WithMany(u => u.Bookings)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Screening)
            .WithMany(s => s.Bookings)
            .HasForeignKey(b => b.ScreeningId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Payment)
            .WithOne(p => p.Booking)
            .HasForeignKey<Payment>(p => p.BookingId);

        builder.HasIndex(b => b.UserId).HasDatabaseName("idx_booking_user");
        builder.HasIndex(b => b.ScreeningId).HasDatabaseName("idx_booking_screening");
        builder.HasIndex(b => new { b.Status, b.ExpiresAt }).HasDatabaseName("idx_booking_status_expiry");
    }
}
