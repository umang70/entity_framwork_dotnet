using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
namespace WebApplication1.DatabaseContext
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions options):base
        (options) 
        {

        }
        public ApplicationDbContext()
        {

        }
        public virtual DbSet<City>Citites { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<City>().HasData(new City() { cityId =Guid.Parse("AF9E1D97-2859-4E17-B991-9FF5B2460417"),cityName="New York" });
            modelBuilder.Entity<City>().HasData(new City() { cityId =Guid.Parse("8EAACDA8-FED3-4EA4-BD89-E5EB107CBD7A"),cityName="London" });
        }
    }
}
