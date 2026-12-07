namespace API.Data.Configurations;

using API.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> entity)
    {
        entity.Property(a => a.ID).UseAutoincrement();

        entity.HasOne(a => a.Warehouse).WithOne(w => w.Address);
        entity.HasOne(a => a.Supplier).WithOne(s => s.Address);
        entity.HasOne(a => a.Client).WithOne(c => c.Address);
    }
}
