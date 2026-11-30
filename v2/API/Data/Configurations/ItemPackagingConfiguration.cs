using API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Data.Configurations;

public class ItemPackagingConfiguration : IEntityTypeConfiguration<ItemPackaging>
{
    public void Configure(EntityTypeBuilder<ItemPackaging> entity)
    {
        entity.Property(preserve => preserve.ID).UseAutoincrement();

        entity.HasMany(package => package.Items).WithOne(item => item.Packaging);
    }
}
