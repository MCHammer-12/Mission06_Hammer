using System.ComponentModel.DataAnnotations;

namespace JoelHiltonFilmCollection.Models;

/// <summary>
/// A film in Joel's collection. Model First design with normalized Category.
/// </summary>
public class Movie
{
    public int Id { get; set; }

    [Required]
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public int Year { get; set; }

    [Required, MaxLength(200)]
    public string Director { get; set; } = string.Empty;

    [Required, MaxLength(10)]
    public string Rating { get; set; } = "PG-13"; // G, PG, PG-13, R

    public bool Edited { get; set; }

    [MaxLength(100)]
    public string? LentTo { get; set; }

    [MaxLength(25)]
    public string? Notes { get; set; }
}
