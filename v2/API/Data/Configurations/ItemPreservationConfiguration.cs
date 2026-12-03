namespace API.Data.Configurations;

using API.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ItemPreservationConfiguration : IEntityTypeConfiguration<ItemPreservation>
{
    public void Configure(EntityTypeBuilder<ItemPreservation> entity)
    {
        entity.Property(preserve => preserve.ID).UseAutoincrement();

        entity.HasMany(preserve => preserve.Items).WithOne(item => item.Preservation);
    }
}
