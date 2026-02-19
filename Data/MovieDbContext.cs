using Microsoft.EntityFrameworkCore;
using JoelHiltonFilmCollection.Models;

namespace JoelHiltonFilmCollection.Data;

/// <summary>
/// DbContext for Joel's movie collection.
/// Uses the JoelHiltonMovieCollection.sqlite database with existing schema.
/// </summary>
public class MovieDbContext : DbContext
{
    public MovieDbContext(DbContextOptions<MovieDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Movie> Movies => Set<Movie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Map to existing table/column names
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories");
            entity.Property(e => e.Id).HasColumnName("CategoryId");
            entity.Property(e => e.Name).HasColumnName("CategoryName");
        });

        modelBuilder.Entity<Movie>(entity =>
        {
            entity.ToTable("Movies");
            entity.Property(e => e.Id).HasColumnName("MovieId");
            entity.Property(e => e.Edited).HasConversion<int>();
            entity.Property(e => e.CopiedToPlex).HasConversion<int>();

            entity.HasOne(m => m.Category)
                .WithMany(c => c.Movies)
                .HasForeignKey(m => m.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
