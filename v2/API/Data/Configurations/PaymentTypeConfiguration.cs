namespace API.Data.Configurations;

using API.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PaymentTypeConfiguration : IEntityTypeConfiguration<PaymentType>
{
    public void Configure(EntityTypeBuilder<PaymentType> entity)
    {
        entity.Property(c => c.ID).UseAutoincrement();

        entity.HasMany(ss => ss.Shipments).WithOne(s => s.PaymentType);
    }
}