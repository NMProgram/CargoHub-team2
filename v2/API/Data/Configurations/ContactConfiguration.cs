namespace API.Data.Configurations;

using API.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> entity)
    {
        entity.Property(contact => contact.ID).UseAutoincrement();

        entity.HasMany(contact => contact.Clients).WithOne(client => client.Contact);
        entity.HasMany(contact => contact.Suppliers).WithOne(s => s.Contact);
        entity.HasMany(contact => contact.Warehouses).WithOne(w => w.Contact);
    }
}
