namespace API.Data.Configurations;

using API.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class TransferConfiguration : IEntityTypeConfiguration<Transfer>
{
    public void Configure(EntityTypeBuilder<Transfer> entity)
    {
        entity.Property(c => c.ID).UseAutoincrement();

        entity.HasMany(t => t.Items).WithMany(item => item.Transfers).UsingEntity<TransferItem>();
        entity.HasOne(t => t.FromLocation);
        entity.HasOne(t => t.ToLocation);
    }
}
