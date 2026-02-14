using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using JoelHiltonFilmCollection.Data;
using JoelHiltonFilmCollection.Models;

namespace JoelHiltonFilmCollection.Controllers;

public class MoviesController : Controller
{
    private readonly MovieDbContext _db;

    public MoviesController(MovieDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        await PopulateCategoryDropdownAsync(cancellationToken);
        return View(new MovieViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MovieViewModel model, CancellationToken cancellationToken)
    {
        if (model.Notes != null && model.Notes.Length > 25)
            ModelState.AddModelError(nameof(MovieViewModel.Notes), "Notes cannot exceed 25 characters.");

        if (!ModelState.IsValid)
        {
            await PopulateCategoryDropdownAsync(cancellationToken);
            return View(model);
        }

        var movie = new Movie
        {
            CategoryId = model.CategoryId,
            Title = model.Title.Trim(),
            Year = model.Year,
            Director = model.Director.Trim(),
            Rating = model.Rating,
            Edited = model.Edited,
            LentTo = string.IsNullOrWhiteSpace(model.LentTo) ? null : model.LentTo.Trim(),
            Notes = string.IsNullOrWhiteSpace(model.Notes) ? null : model.Notes.Trim()
        };

        _db.Movies.Add(movie);
        await _db.SaveChangesAsync(cancellationToken);

        TempData["Message"] = $"\"{movie.Title}\" has been added to the collection.";
        return RedirectToAction(nameof(Create));
    }

    private async Task PopulateCategoryDropdownAsync(CancellationToken cancellationToken)
    {
        ViewBag.Categories = new SelectList(
            await _db.Categories.OrderBy(c => c.Name).ToListAsync(cancellationToken),
            nameof(Category.Id),
            nameof(Category.Name));
    }
}
