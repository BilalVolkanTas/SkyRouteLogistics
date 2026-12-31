using Microsoft.EntityFrameworkCore;

namespace SkyRouteLogistics.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Flight> Flights { get; set; }
        public DbSet<CargoContainer> CargoContainers { get; set; }
    }
}
