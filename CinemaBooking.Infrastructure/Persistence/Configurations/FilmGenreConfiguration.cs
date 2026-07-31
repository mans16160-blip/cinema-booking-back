using CinemaBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.Persistence.Configurations;

public class FilmGenreConfiguration : IEntityTypeConfiguration<FilmGenre>
{
    public void Configure(EntityTypeBuilder<FilmGenre> builder)
    {
        builder.ToTable("FilmGenre");
        builder.HasKey(fg => new { fg.FilmId, fg.GenreId });

        builder.Property(fg => fg.FilmId).HasColumnName("film_id");
        builder.Property(fg => fg.GenreId).HasColumnName("genre_id");

        builder.HasOne(fg => fg.Film)
            .WithMany(f => f.FilmGenres)
            .HasForeignKey(fg => fg.FilmId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(fg => fg.Genre)
            .WithMany(g => g.FilmGenres)
            .HasForeignKey(fg => fg.GenreId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
