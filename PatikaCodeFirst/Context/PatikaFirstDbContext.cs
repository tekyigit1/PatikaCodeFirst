using Microsoft.EntityFrameworkCore;
using PatikaCodeFirst.Models;

namespace PatikaCodeFirst.Context;

public sealed class PatikaFirstDbContext : DbContext
{
    public PatikaFirstDbContext() { }                          // <-- parametresiz ctor VAR
    public PatikaFirstDbContext(DbContextOptions<PatikaFirstDbContext> options) : base(options) { }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Game> Games => Set<Game>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=PatikaCodeFirstDb1;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true");
    }
}
