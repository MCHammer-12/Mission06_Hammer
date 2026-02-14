namespace JoelHiltonFilmCollection.Models;

/// <summary>
/// Category of a film (e.g. Comedy, Drama, Action/Adventure).
/// Normalized lookup table for movie categories.
/// </summary>
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
