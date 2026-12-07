namespace API.Data.Configurations;

using API.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ItemAssortmentConfiguration : IEntityTypeConfiguration<ItemAssortment>
{
    public void Configure(EntityTypeBuilder<ItemAssortment> entity)
    {
        entity.Property(assort => assort.ID).UseAutoincrement();

        entity.HasMany(assort => assort.Items).WithOne(item => item.Assortment);
    }
}
