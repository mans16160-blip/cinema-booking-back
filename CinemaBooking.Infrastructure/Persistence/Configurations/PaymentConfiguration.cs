using CinemaBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.Persistence.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payment");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Amount).HasColumnName("amount").HasColumnType("decimal(8,2)").IsRequired();
        builder.Property(p => p.Provider).HasColumnName("provider").HasMaxLength(50).IsRequired();
        builder.Property(p => p.ProviderTransactionId).HasColumnName("provider_transaction_id").HasMaxLength(255);
        builder.Property(p => p.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(p => p.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");
        
        builder.Property(p => p.BookingId).HasColumnName("booking_id");
        builder.HasIndex(p => p.BookingId).HasDatabaseName("idx_payment_booking");
    }
}
