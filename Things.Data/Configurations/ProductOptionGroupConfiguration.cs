using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Things.Data.Entities;

namespace Things.Data.Configurations;

public class ProductOptionGroupConfiguration
    : IEntityTypeConfiguration<ProductOptionGroup>
{
    public void Configure(EntityTypeBuilder<ProductOptionGroup> builder)
    {
        builder.ToTable("ProductOptionGroup");

        builder.HasOne(productOptionGroup => productOptionGroup.Product)
            .WithMany(product => product.ProductOptionGroups)
            .HasForeignKey(productOptionGroup => productOptionGroup.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(productOptionGroup => productOptionGroup.OptionGroup)
            .WithMany(optionGroup => optionGroup.ProductOptionGroups)
            .HasForeignKey(productOptionGroup => productOptionGroup.OptionGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(productOptionGroup =>
            new { productOptionGroup.ProductId, productOptionGroup.OptionGroupId })
            .IsUnique();
    }
}