using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore; // [Precision] için

namespace PatikaCodeFirst.Models;

public sealed class Game
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = null!;

    [Required, MaxLength(30)]
    public string Platform { get; set; } = null!;

    [Precision(3, 1)]
    [Range(0, 10)]
    public decimal Rating { get; set; }
}
