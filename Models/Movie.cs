using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JoelHiltonFilmCollection.Models;

/// <summary>
/// A film in Joel's collection.
/// Maps to the Movies table in JoelHiltonMovieCollection.sqlite.
/// </summary>
public class Movie
{
    [Column("MovieId")]
    public int Id { get; set; }

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public int Year { get; set; }

    [MaxLength(200)]
    public string? Director { get; set; }

    [MaxLength(20)]
    public string? Rating { get; set; }

    [Required]
    public bool Edited { get; set; }

    [MaxLength(100)]
    public string? LentTo { get; set; }

    [Required]
    public bool CopiedToPlex { get; set; }

    [MaxLength(25)]
    public string? Notes { get; set; }
}
