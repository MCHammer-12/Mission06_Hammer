using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using JoelHiltonFilmCollection.Data;
using JoelHiltonFilmCollection.Models;

namespace JoelHiltonFilmCollection.Controllers;

/// <summary>
/// Controller for viewing, adding, editing, and deleting movies in Joel's collection.
/// </summary>
public class MoviesController : Controller
{
    private readonly MovieDbContext _db;

    public MoviesController(MovieDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Lists all movies in the collection with a Bootstrap-styled table.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var movies = await _db.Movies
            .Include(m => m.Category)
            .OrderBy(m => m.Title)
            .ToListAsync(cancellationToken);
        return View(movies);
    }

    /// <summary>
    /// Displays the form to add a new movie.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        await PopulateCategoryDropdownAsync(cancellationToken);
        return View(new MovieViewModel());
    }

    /// <summary>
    /// Validates and saves a new movie. Required: Title, Year, Edited, CopiedToPlex. Year >= 1888.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MovieViewModel model, CancellationToken cancellationToken)
    {
        ValidateMovieViewModel(model);

        if (!ModelState.IsValid)
        {
            await PopulateCategoryDropdownAsync(cancellationToken);
            return View(model);
        }

        var movie = ViewModelToMovie(model);
        _db.Movies.Add(movie);
        await _db.SaveChangesAsync(cancellationToken);

        TempData["Message"] = $"\"{movie.Title}\" has been added to the collection.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Displays the form to edit an existing movie.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var movie = await _db.Movies.FindAsync(new object[] { id }, cancellationToken);
        if (movie == null)
            return NotFound();

        await PopulateCategoryDropdownAsync(cancellationToken);
        var model = MovieToViewModel(movie);
        return View(model);
    }

    /// <summary>
    /// Validates and saves changes to an existing movie.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MovieViewModel model, CancellationToken cancellationToken)
    {
        if (model.MovieId == null)
            return BadRequest();

        var movie = await _db.Movies.FindAsync(new object[] { model.MovieId.Value }, cancellationToken);
        if (movie == null)
            return NotFound();

        ValidateMovieViewModel(model);

        if (!ModelState.IsValid)
        {
            await PopulateCategoryDropdownAsync(cancellationToken);
            return View(model);
        }

        UpdateMovieFromViewModel(movie, model);
        await _db.SaveChangesAsync(cancellationToken);

        TempData["Message"] = $"\"{movie.Title}\" has been updated.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Displays a confirmation page before deleting a movie.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var movie = await _db.Movies
            .Include(m => m.Category)
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        if (movie == null)
            return NotFound();

        return View(movie);
    }

    /// <summary>
    /// Permanently removes the movie from the collection.
    /// </summary>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var movie = await _db.Movies.FindAsync(new object[] { id }, cancellationToken);
        if (movie == null)
            return NotFound();

        var title = movie.Title;
        _db.Movies.Remove(movie);
        await _db.SaveChangesAsync(cancellationToken);

        TempData["Message"] = $"\"{title}\" has been removed from the collection.";
        return RedirectToAction(nameof(Index));
    }

    private void ValidateMovieViewModel(MovieViewModel model)
    {
        if (model.Notes != null && model.Notes.Length > 25)
            ModelState.AddModelError(nameof(MovieViewModel.Notes), "Notes cannot exceed 25 characters.");
    }

    private static Movie ViewModelToMovie(MovieViewModel model)
    {
        return new Movie
        {
            CategoryId = model.CategoryId,
            Title = model.Title.Trim(),
            Year = model.Year,
            Director = string.IsNullOrWhiteSpace(model.Director) ? null : model.Director.Trim(),
            Rating = string.IsNullOrWhiteSpace(model.Rating) ? null : model.Rating.Trim(),
            Edited = model.Edited,
            LentTo = string.IsNullOrWhiteSpace(model.LentTo) ? null : model.LentTo.Trim(),
            CopiedToPlex = model.CopiedToPlex,
            Notes = string.IsNullOrWhiteSpace(model.Notes) ? null : model.Notes.Trim()
        };
    }

    private static MovieViewModel MovieToViewModel(Movie movie)
    {
        return new MovieViewModel
        {
            MovieId = movie.Id,
            CategoryId = movie.CategoryId,
            Title = movie.Title,
            Year = movie.Year,
            Director = movie.Director,
            Rating = movie.Rating,
            Edited = movie.Edited,
            LentTo = movie.LentTo,
            CopiedToPlex = movie.CopiedToPlex,
            Notes = movie.Notes
        };
    }

    private static void UpdateMovieFromViewModel(Movie movie, MovieViewModel model)
    {
        movie.CategoryId = model.CategoryId;
        movie.Title = model.Title.Trim();
        movie.Year = model.Year;
        movie.Director = string.IsNullOrWhiteSpace(model.Director) ? null : model.Director.Trim();
        movie.Rating = string.IsNullOrWhiteSpace(model.Rating) ? null : model.Rating.Trim();
        movie.Edited = model.Edited;
        movie.LentTo = string.IsNullOrWhiteSpace(model.LentTo) ? null : model.LentTo.Trim();
        movie.CopiedToPlex = model.CopiedToPlex;
        movie.Notes = string.IsNullOrWhiteSpace(model.Notes) ? null : model.Notes.Trim();
    }

    private async Task PopulateCategoryDropdownAsync(CancellationToken cancellationToken)
    {
        ViewBag.Categories = new SelectList(
            await _db.Categories.OrderBy(c => c.Name).ToListAsync(cancellationToken),
            nameof(Category.Id),
            nameof(Category.Name));
    }
}
