using API.Models;
using Microsoft.EntityFrameworkCore;

namespace Project.Data;

public class CargoDbContext(DbContextOptions<CargoDbContext> options) : DbContext(options)
{
    public DbSet<Address> Addresses { get; init; }
}