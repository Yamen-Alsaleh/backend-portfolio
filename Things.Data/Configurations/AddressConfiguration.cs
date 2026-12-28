using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Things.Data.Entities;

namespace Things.Data.Configurations;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable("CustomerAddress");

        builder.Property(address => address.Name).HasMaxLength(50);
        builder.Property(address => address.City).HasMaxLength(50);
        builder.Property(address => address.Area).HasMaxLength(50);
        builder.Property(address => address.Street).HasMaxLength(100);
        builder.Property(address => address.BuildingNo)
            .HasMaxLength(10);

        builder.Property(address => address.Floor)
            .HasMaxLength(10)
            .HasColumnName("FloorNo");

        builder.Property(address => address.DriverNote).HasMaxLength(200);
        builder.Property(address => address.Latitude).HasPrecision(9, 6);
        builder.Property(address => address.Longitude).HasPrecision(9, 6);

        builder.HasOne(address => address.Customer)
            .WithMany(customer => customer.Addresses)
            .HasForeignKey(address => address.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
