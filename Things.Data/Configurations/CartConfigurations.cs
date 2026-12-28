using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Things.Data.Entities;

namespace Things.Data.Configurations;

public class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("Cart");

        builder.HasOne(cart => cart.Customer)
            .WithOne(customer => customer.Cart)
            .HasForeignKey<Cart>(cart => cart.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cart => cart.Store)
            .WithMany(store => store.Carts)
            .HasForeignKey(cart => cart.StoreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}