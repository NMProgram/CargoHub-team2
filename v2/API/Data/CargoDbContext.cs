namespace API.Data;

using Models;
using Microsoft.EntityFrameworkCore;

public class CargoHubDbContext(DbContextOptions<CargoHubDbContext> options) : DbContext(options)
{
    public DbSet<Address> Addresses => Set<Address>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Address>().Property(a => a.ID).ValueGeneratedOnAdd();
    }
}