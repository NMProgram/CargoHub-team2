namespace API.Data.Configurations;

using API.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> entity)
    {
        entity.Property(u => u.ID).UseAutoincrement();

        entity.HasMany(u => u.Roles)
        .WithMany(r => r.Users)
        .UsingEntity<UserRole>();
    }
}
