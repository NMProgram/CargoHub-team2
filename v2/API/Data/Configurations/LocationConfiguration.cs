using API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Data.Configurations;

public class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> entity)
    {
        entity.Property(l => l.ID).UseAutoincrement();

        entity.HasOne(l => l.Inventory).WithMany(inv => inv.Locations);
        entity.HasOne(l => l.Warehouse).WithMany(w => w.Locations);
        entity.HasMany(l => l.Transfers).WithOne(t => t.FromLocation);
        entity.HasMany(l => l.Transfers).WithOne(t => t.ToLocation);
    }
}