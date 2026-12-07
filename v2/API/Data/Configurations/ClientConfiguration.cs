namespace API.Data.Configurations;

using API.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> entity)
    {
        entity.Property(client => client.ID).UseAutoincrement();

        entity.HasOne(client => client.Address).WithOne(a => a.Client);
        entity.HasOne(client => client.Contact).WithMany(contact => contact.Clients);
    }
}
