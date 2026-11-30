using API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Data.Configurations;

public class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
{
    public void Configure(EntityTypeBuilder<Inventory> entity)
    {
        entity.HasKey(inv => new { inv.ItemID, inv.LocationID });

        entity.HasMany(inv => inv.Items).WithOne(item => item.Inventory);
        entity.HasMany(inv => inv.Locations).WithOne(location => location.Inventory);
    }
}