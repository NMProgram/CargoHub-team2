using API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Data.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> entity)
    {
        entity.Property(u => u.ID).UseAutoincrement();

        entity.HasMany(r => r.Users)
        .WithMany(u => u.Roles)
        .UsingEntity<UserRole>();
    }
}