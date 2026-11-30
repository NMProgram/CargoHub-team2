using API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Data.Configurations;

public class ShippingMethodConfiguration : IEntityTypeConfiguration<ShippingMethod>
{
    public void Configure(EntityTypeBuilder<ShippingMethod> entity)
    {
        entity.Property(c => c.ID).UseAutoincrement();

        entity.HasMany(ss => ss.Shipments).WithOne(s => s.Method);
    }
}