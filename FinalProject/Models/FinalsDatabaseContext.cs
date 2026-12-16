using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Models;

public class FinalsDatabaseContext(DbContextOptions<FinalsDatabaseContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<StoreItem> StoreItems { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // Keep this call. Appearently its needed for Identity tables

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