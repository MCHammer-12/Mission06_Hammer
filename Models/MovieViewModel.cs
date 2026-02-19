using System.ComponentModel.DataAnnotations;

namespace JoelHiltonFilmCollection.Models;

/// <summary>
/// View model for create/edit movie forms.
/// Required: Title, Year, Edited, CopiedToPlex. Year must be >= 1888.
/// </summary>
public class MovieViewModel
{
    public int? MovieId { get; set; }

    [Display(Name = "Category")]
    public int? CategoryId { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(200)]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Year is required.")]
    [Range(1888, 2100, ErrorMessage = "Year must be 1888 or later (first movie was 1888).")]
    [Display(Name = "Year")]
    public int Year { get; set; }

    [MaxLength(200)]
    [Display(Name = "Director")]
    public string? Director { get; set; }

    [MaxLength(20)]
    [Display(Name = "Rating")]
    public string? Rating { get; set; }

    [Required(ErrorMessage = "Edited is required.")]
    [Display(Name = "Edited")]
    public bool Edited { get; set; }

    [MaxLength(100)]
    [Display(Name = "Lent To")]
    public string? LentTo { get; set; }

    [Required(ErrorMessage = "Copied to Plex is required.")]
    [Display(Name = "Copied to Plex")]
    public bool CopiedToPlex { get; set; }

    [MaxLength(25, ErrorMessage = "Notes cannot exceed 25 characters.")]
    [Display(Name = "Notes")]
    public string? Notes { get; set; }
}
