using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Things.Data.Entities;

namespace Things.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Product");

        builder.Property(product => product.SectionName).HasMaxLength(50);
        builder.Property(product => product.Name).HasMaxLength(100);
        builder.Property(product => product.Price).HasPrecision(18, 3);

        builder.HasOne(product => product.Store)
            .WithMany(store => store.Products)
            .HasForeignKey(product => product.StoreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}