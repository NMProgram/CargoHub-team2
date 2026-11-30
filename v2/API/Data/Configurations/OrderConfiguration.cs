using API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> entity)
    {
        entity.Property(o => o.ID).UseAutoincrement();

        entity.HasOne(o => o.ShipToClient).WithMany(c => c.Orders);
        entity.HasOne(o => o.BillToClient).WithMany(c => c.Orders);
        entity.HasOne(o => o.Client).WithMany(c => c.Orders);
        entity.HasOne(o => o.Warehouse).WithMany(w => w.Orders);

        entity.HasMany(o => o.Shipments).WithOne(s => s.Order);

        entity.HasMany(o => o.Items).WithMany(item => item.Orders).UsingEntity<OrderItem>();
    }
}