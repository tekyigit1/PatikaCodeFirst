using System.ComponentModel.DataAnnotations;

namespace PatikaCodeFirst.Models;

public sealed class Movie
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Title { get; set; } = null!;

    [Required, MaxLength(50)]
    public string Genre { get; set; } = null!;

    [Range(1888, 3000)]
    public int ReleaseYear { get; set; }
}
