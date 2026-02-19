using System.ComponentModel.DataAnnotations.Schema;

namespace JoelHiltonFilmCollection.Models;

/// <summary>
/// Category of a film (e.g. Comedy, Drama, Action/Adventure).
/// Maps to the Categories table in JoelHiltonMovieCollection.sqlite.
/// </summary>
public class Category
{
    [Column("CategoryId")]
    public int Id { get; set; }

    [Column("CategoryName")]
    public string Name { get; set; } = string.Empty;

    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
