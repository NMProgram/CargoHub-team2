using API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Data.Configurations;

public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> entity)
    {
        entity.Property(c => c.ID).UseAutoincrement();

        entity.HasOne(warehouse => warehouse.Address).WithOne(a => a.Warehouse);
        entity.HasOne(warehouse => warehouse.Contact).WithMany(contact => contact.Warehouses);
    }
}
