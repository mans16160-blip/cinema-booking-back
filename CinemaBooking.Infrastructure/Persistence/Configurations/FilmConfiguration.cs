using CinemaBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.Persistence.Configurations;

public class FilmConfiguration : IEntityTypeConfiguration<Film>
{
    public void Configure(EntityTypeBuilder<Film> builder)
    {
        builder.ToTable("Film");
        builder.HasKey(f => f.Id);

        builder.Property(f => f.Title).HasColumnName("title").HasMaxLength(255).IsRequired();
        builder.Property(f => f.ReleaseDate).HasColumnName("release_date").IsRequired();
        builder.Property(f => f.RuntimeMinutes).HasColumnName("runtime_minutes").IsRequired();
        builder.Property(f => f.ThumbnailUrl).HasColumnName("thumbnail_url").HasMaxLength(500);
        builder.Property(f => f.TrailerUrl).HasColumnName("trailer_url").HasMaxLength(500);
        builder.Property(f => f.Description).HasColumnName("description").HasColumnType("text");
        builder.Property(f => f.AgeRating).HasColumnName("age_rating").HasMaxLength(10);
        builder.Property(f => f.Language).HasColumnName("language").HasMaxLength(50);
        builder.Property(f => f.IsActive).HasColumnName("is_active").HasDefaultValue(true);
        builder.Property(f => f.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasIndex(f => f.Title).HasDatabaseName("idx_film_title");
        builder.HasIndex(f => new { f.IsActive, f.ReleaseDate }).HasDatabaseName("idx_film_active_release");
    }
}
