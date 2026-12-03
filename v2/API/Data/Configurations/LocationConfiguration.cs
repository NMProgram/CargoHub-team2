namespace API.Data.Configurations;

using API.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> entity)
    {
        entity.Property(l => l.ID).UseAutoincrement();

        entity.HasMany(l => l.Items).WithMany(item => item.Locations).UsingEntity<Inventory>();

        entity.HasOne(l => l.Warehouse).WithMany(w => w.Locations);
    }
}