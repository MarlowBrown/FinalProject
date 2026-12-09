using Microsoft.EntityFrameworkCore;

namespace FinalProject.Models;

public class FinalsDatabaseContext(DbContextOptions<FinalsDatabaseContext> options) : DbContext(options)
{
    
    public DbSet<User> Users { get; set; }
    public DbSet<StoreItem> StoreItems { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User
            {
                UserId = 1,
                FirstName = "Marcus",
                LastName = "Holloway",
                UserName = "marcus_h_27",
                Password = "RedKite71",
                IsAdmin = false
            },
            new User
            {
                UserId = 2,
                FirstName = "Elise",
                LastName = "Vandermeer",
                UserName = "elise.vdmr",
                Password = "BlueHarbor24",
                IsAdmin = false
            },
            new User
            {
                UserId = 3,
                FirstName = "Dario",
                LastName = "Catellanos",
                UserName = "dcastellanos88",
                Password = "LemonCactus93",
                IsAdmin = false
            },
            new User
            {
                UserId = 4,
                FirstName = "Naomi",
                LastName = "Ashford",
                UserName = "naomi_ash_04",
                Password = "VelvetOrbit58",
                IsAdmin = true
            }
        );

        modelBuilder.Entity<StoreItem>().HasData(
            new StoreItem
            {
                StoreItemId = 1,
                Name = "Dummy",
                Description = "Lorem Ipsum",
                Price = 10f
            }
        );
    }
}