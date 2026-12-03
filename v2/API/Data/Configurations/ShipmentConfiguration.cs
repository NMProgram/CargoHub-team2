namespace API.Data.Configurations;

using API.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> entity)
    {
        entity.Property(s => s.ID).UseAutoincrement();

        entity.HasOne(s => s.Status).WithMany(status => status.Shipments);
        entity.HasOne(s => s.Order).WithMany(o => o.Shipments);
        entity.HasOne(s => s.Method).WithMany(m => m.Shipments);
        entity.HasOne(s => s.PaymentType).WithMany(p => p.Shipments);
        entity.HasMany(s => s.Items).WithMany(item => item.Shipments).UsingEntity<ShipmentItem>();
    }
}
