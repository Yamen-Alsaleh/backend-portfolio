using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Things.Data.Entities;

namespace Things.Data.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customer");

        builder.Property(customer => customer.FirstName).HasMaxLength(50);
        builder.Property(customer => customer.LastName).HasMaxLength(50);
        builder.Property(customer => customer.Phone).HasMaxLength(15).IsUnicode(false);

        builder.HasIndex(customer => customer.Phone).IsUnique();
    }
}
