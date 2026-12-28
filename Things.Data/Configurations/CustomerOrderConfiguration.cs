using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Things.Data.Entities;

namespace Things.Data.Configurations;

public class CustomerOrderConfiguration : IEntityTypeConfiguration<CustomerOrder>
{
    public void Configure(EntityTypeBuilder<CustomerOrder> builder)
    {
        builder.ToTable("CustomerOrder");

        builder.Property(order => order.OrderNote).HasMaxLength(200);
        builder.Property(order => order.DeliveryFee).HasPrecision(18, 3);

        builder.Property(order => order.PlacedAtUtc).HasPrecision(0);
        builder.Property(order => order.AcceptedAtUtc).HasPrecision(0);
        builder.Property(order => order.PickedUpAtUtc).HasPrecision(0);
        builder.Property(order => order.DeliveredAtUtc).HasPrecision(0);
        builder.Property(order => order.ClosedAtUtc).HasPrecision(0);

        builder.Property(order => order.CloseReason).HasMaxLength(200);

        builder.HasOne(order => order.Customer)
            .WithMany(customer => customer.CustomerOrders)
            .HasForeignKey(order => order.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(order => order.Store)
            .WithMany(store => store.CustomerOrders)
            .HasForeignKey(order => order.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(order => order.DeliveryAddress)
            .WithMany(address => address.CustomerOrders)
            .HasForeignKey(order => order.DeliveryAddressId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(order => order.Driver)
            .WithMany(driver => driver.CustomerOrders)
            .HasForeignKey(order => order.DriverId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}