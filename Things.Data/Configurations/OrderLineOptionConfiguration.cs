using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Things.Data.Entities;

namespace Things.Data.Configurations;

public class OrderLineOptionConfiguration : IEntityTypeConfiguration<OrderLineOption>
{
    public void Configure(EntityTypeBuilder<OrderLineOption> builder)
    {
        builder.ToTable("OrderLineOption");

        builder.Property(orderLineOption => orderLineOption.OptionName)
            .HasMaxLength(50);

        builder.Property(orderLineOption => orderLineOption.PriceDelta)
            .HasPrecision(18, 3);

        builder.HasOne(orderLineOption => orderLineOption.OrderLine)
            .WithMany(orderLine => orderLine.OrderLineOptions)
            .HasForeignKey(orderLineOption => orderLineOption.OrderLineId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}