namespace API.Data.Configurations;

using API.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ShipmentStatusConfiguration : IEntityTypeConfiguration<ShipmentStatus>
{
    public void Configure(EntityTypeBuilder<ShipmentStatus> entity)
    {
        entity.Property(c => c.ID).UseAutoincrement();

        entity.HasMany(ss => ss.Shipments).WithOne(s => s.Status);
    }
}
