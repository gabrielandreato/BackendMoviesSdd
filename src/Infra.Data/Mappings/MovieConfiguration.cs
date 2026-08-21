using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infra.Data.Mappings;

/// <summary>
/// EF Core mapping for the <see cref="Movie"/> entity.
/// </summary>
public class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> builder)
    {
        builder.ToTable("Movies");

        builder.HasKey(movie => movie.Id);

        builder.Property(movie => movie.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(movie => movie.Synopsis)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(movie => movie.ReleaseYear)
            .IsRequired();

        builder.Property(movie => movie.DurationInMinutes)
            .IsRequired();

        builder.Property(movie => movie.Genre)
            .IsRequired()
            .HasColumnType("integer");

        builder.HasIndex(movie => movie.Genre);
    }
}
