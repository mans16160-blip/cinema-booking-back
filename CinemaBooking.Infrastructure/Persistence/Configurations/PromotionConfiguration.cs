using CinemaBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.Persistence.Configurations;

public class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        builder.ToTable("Promotion");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.HasIndex(p => p.Code).IsUnique();

        builder.Property(p => p.DiscountPercent).HasColumnName("discount_percent").HasColumnType("decimal(5,2)").IsRequired();
        builder.Property(p => p.ValidFrom).HasColumnName("valid_from").IsRequired();
        builder.Property(p => p.ValidTo).HasColumnName("valid_to").IsRequired();
        builder.Property(p => p.UsageLimit).HasColumnName("usage_limit");
        builder.Property(p => p.TimesUsed).HasColumnName("times_used").HasDefaultValue(0);
    }
}
