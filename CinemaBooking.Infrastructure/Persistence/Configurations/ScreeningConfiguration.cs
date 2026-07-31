using CinemaBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.Persistence.Configurations;

public class ScreeningConfiguration : IEntityTypeConfiguration<Screening>
{
    public void Configure(EntityTypeBuilder<Screening> builder)
    {
        builder.ToTable("Screening");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.StartDateTime).HasColumnName("start_datetime").IsRequired();
        builder.Property(s => s.Language).HasColumnName("language").HasMaxLength(50);
        builder.Property(s => s.Subtitles).HasColumnName("subtitles").HasMaxLength(50);
        builder.Property(s => s.BasePrice).HasColumnName("base_price").HasColumnType("decimal(6,2)").IsRequired();
        builder.Property(s => s.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(s => s.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");
        
        builder.Property(s => s.FilmId).HasColumnName("film_id");
        builder.Property(s => s.SalonId).HasColumnName("salon_id");
        
        builder.HasOne(s => s.Film)
            .WithMany(f => f.Screenings)
            .HasForeignKey(s => s.FilmId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Salon)
            .WithMany(sal => sal.Screenings)
            .HasForeignKey(s => s.SalonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(s => s.FilmId).HasDatabaseName("idx_screening_film");
        builder.HasIndex(s => new { s.SalonId, s.StartDateTime }).HasDatabaseName("idx_screening_salon_time");
        builder.HasIndex(s => s.StartDateTime).HasDatabaseName("idx_screening_start");
    }
}
