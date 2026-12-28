using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Things.Data.Entities;

namespace Things.Data.Configurations;

public class CartLineConfiguration : IEntityTypeConfiguration<CartLine>
{
    public void Configure(EntityTypeBuilder<CartLine> builder)
    {
        builder.ToTable("CartLine");

        builder.Property(cartLine => cartLine.Note).HasMaxLength(200);

        builder.HasOne(cartLine => cartLine.Cart)
            .WithMany(cart => cart.CartLines)
            .HasForeignKey(cartLine => cartLine.CartId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cartLine => cartLine.Product)
            .WithMany(product => product.CartLines)
            .HasForeignKey(cartLine => cartLine.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}