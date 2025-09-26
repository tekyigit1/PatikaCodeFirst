using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PatikaCodeFirst.Context
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<PatikaFirstDbContext>
    {
        public PatikaFirstDbContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<PatikaFirstDbContext>()
                .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=PatikaCodeFirstDb1;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true")
                .Options;

            return new PatikaFirstDbContext(options);
        }
    }
}
