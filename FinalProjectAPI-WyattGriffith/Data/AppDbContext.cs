using FinalProjectAPI_WyattGriffith.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectAPI_WyattGriffith.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<wyattinfo> wyattinfo { get; set; }

        public DbSet<videogameinfo> videogameinfo { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<wyattinfo>().HasData(new wyattinfo()
            {
                Id = 1,
                Name = "Wyatt Griffith",
                CollegeProgram = "Information Technology",
                Year = "Sophomore",
                FavoriteMajorCourse = "Programming II",
                FavoriteElectiveCourse = "Solar System"
            }
            );
            modelBuilder.Entity<videogameinfo>().HasData(new videogameinfo()
            {
                Id = "1",
                Title = "The Legend of Zelda: Breath of the Wild",
                Genre = "Action-adventure",
                Platform = "Nintendo Switch",
                Developer = "Nintendo EPD",
                ReleaseYear = 2017
            }
            );
        }
    }
}
