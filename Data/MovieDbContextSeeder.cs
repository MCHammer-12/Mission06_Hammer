using Microsoft.EntityFrameworkCore;
using JoelHiltonFilmCollection.Models;

namespace JoelHiltonFilmCollection.Data;

public static class MovieDbContextSeeder
{
    private static readonly string[] CategoryNames = new[]
    {
        "Action/Adventure", "Comedy", "Drama", "Family", "Horror/Suspense",
        "Miscellaneous", "Television", "VHS"
    };

    public static async Task SeedIfEmptyAsync(MovieDbContext db)
    {
        if (!await db.Categories.AnyAsync())
        {
            for (var i = 0; i < CategoryNames.Length; i++)
                await db.Categories.AddAsync(new Category { Id = i + 1, Name = CategoryNames[i] });
            await db.SaveChangesAsync();
        }

        if (await db.Movies.AnyAsync())
            return;

        var comedy = await db.Categories.FirstAsync(c => c.Name == "Comedy");
        var drama = await db.Categories.FirstAsync(c => c.Name == "Drama");
        var action = await db.Categories.FirstAsync(c => c.Name == "Action/Adventure");

        var seedMovies = new[]
        {
            new Movie { CategoryId = comedy.Id, Title = "The Princess Bride", Year = 1987, Director = "Rob Reiner", Rating = "PG", Edited = false, Notes = "Inconceivable!" },
            new Movie { CategoryId = drama.Id, Title = "The Shawshank Redemption", Year = 1994, Director = "Frank Darabont", Rating = "R", Edited = true, Notes = "Classic." },
            new Movie { CategoryId = action.Id, Title = "The Dark Knight", Year = 2008, Director = "Christopher Nolan", Rating = "PG-13", Edited = false, Notes = "Why so serious?" }
        };

        await db.Movies.AddRangeAsync(seedMovies);
        await db.SaveChangesAsync();
    }
}
