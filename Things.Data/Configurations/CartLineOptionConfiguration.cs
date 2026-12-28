using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Things.Data.Entities;

namespace Things.Data.Configurations;

public class CartLineOptionConfiguration : IEntityTypeConfiguration<CartLineOption>
{
    public void Configure(EntityTypeBuilder<CartLineOption> builder)
    {
        builder.ToTable("CartLineOption");

        builder.HasOne(cartLineOption => cartLineOption.CartLine)
            .WithMany(cartLine => cartLine.CartLineOptions)
            .HasForeignKey(cartLineOption => cartLineOption.CartLineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cartLineOption => cartLineOption.OptionItem)
            .WithMany(optionItem => optionItem.CartLineOptions)
            .HasForeignKey(cartLineOption => cartLineOption.OptionItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(cartLineOption =>
            new { cartLineOption.CartLineId, cartLineOption.OptionItemId })
            .IsUnique();
    }
}