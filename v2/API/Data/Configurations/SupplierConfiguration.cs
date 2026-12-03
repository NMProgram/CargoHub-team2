namespace API.Data.Configurations;

using API.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> entity)
    {
        entity.Property(c => c.ID).UseAutoincrement();

        entity.HasOne(supplier => supplier.Address).WithOne(a => a.Supplier);
        entity.HasOne(supplier => supplier.Contact).WithMany(contact => contact.Suppliers);
    }
}