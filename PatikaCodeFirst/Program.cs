using PatikaCodeFirst.Context;
using PatikaCodeFirst.Models;

using var db = new PatikaFirstDbContext();

// İlk çalıştırmada örnek veri ekle
if (!db.Movies.Any() && !db.Games.Any())
{
    db.Movies.AddRange(
        new Movie { Title = "Inception", Genre = "Action", ReleaseYear = 2010 },
        new Movie { Title = "Amélie", Genre = "Comedy", ReleaseYear = 2001 }
    );

    db.Games.AddRange(
        new Game { Name = "The Witcher 3", Platform = "PC", Rating = 9.5m },
        new Game { Name = "God of War", Platform = "PlayStation", Rating = 9.3m }
    );

    db.SaveChanges();
}

Console.WriteLine($"Movies: {db.Movies.Count()}, Games: {db.Games.Count()}");
