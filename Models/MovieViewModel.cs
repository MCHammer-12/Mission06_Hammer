using System.ComponentModel.DataAnnotations;

namespace JoelHiltonFilmCollection.Models;

/// <summary>
/// View model for the add-movie form. Edited, LentTo, and Notes are optional.
/// </summary>
public class MovieViewModel
{
    [Required(ErrorMessage = "Category is required.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(200)]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Year is required.")]
    [Range(1900, 2100, ErrorMessage = "Year must be between 1900 and 2100.")]
    [Display(Name = "Year")]
    public int Year { get; set; }

    [Required(ErrorMessage = "Director is required.")]
    [MaxLength(200)]
    [Display(Name = "Director")]
    public string Director { get; set; } = string.Empty;

    [Required(ErrorMessage = "Rating is required.")]
    [RegularExpression(@"^(G|PG|PG-13|R)$", ErrorMessage = "Rating must be G, PG, PG-13, or R.")]
    [Display(Name = "Rating")]
    public string Rating { get; set; } = "PG-13";

    [Display(Name = "Edited")]
    public bool Edited { get; set; }

    [MaxLength(100)]
    [Display(Name = "Lent To")]
    public string? LentTo { get; set; }

    [MaxLength(25, ErrorMessage = "Notes cannot exceed 25 characters.")]
    [Display(Name = "Notes")]
    public string? Notes { get; set; }
}
