namespace API.Data.Configurations;

using API.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> entity)
    {
        entity.Property(preserve => preserve.ID).UseAutoincrement();

        entity.HasOne(item => item.Assortment).WithMany(assort => assort.Items);
        entity.HasOne(item => item.Packaging).WithMany(package => package.Items);
        entity.HasOne(item => item.Preservation).WithMany(preserve => preserve.Items);
        entity.HasOne(item => item.Supplier).WithMany(supp => supp.Items);

        entity.HasMany(item => item.Locations).WithMany(l => l.Items).UsingEntity<Inventory>();

        entity.HasMany(item => item.Transfers).WithMany(t => t.Items).UsingEntity<TransferItem>();
    }
}
