namespace API.Data.Configurations;

using API.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ItemPackagingConfiguration : IEntityTypeConfiguration<ItemPackaging>
{
    public void Configure(EntityTypeBuilder<ItemPackaging> entity)
    {
        entity.Property(preserve => preserve.ID).UseAutoincrement();

        entity.HasMany(package => package.Items).WithOne(item => item.Packaging);
    }
}
