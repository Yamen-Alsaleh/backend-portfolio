using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Things.Data.Entities;

namespace Things.Data.Configurations;

public class OrderLineConfiguration : IEntityTypeConfiguration<OrderLine>
{
    public void Configure(EntityTypeBuilder<OrderLine> builder)
    {
        builder.ToTable("OrderLine");

        builder.Property(orderLine => orderLine.ProductName).HasMaxLength(100);
        builder.Property(orderLine => orderLine.UnitPrice).HasPrecision(18, 3);
        builder.Property(orderLine => orderLine.Note).HasMaxLength(200);

        builder.HasOne(orderLine => orderLine.CustomerOrder)
            .WithMany(order => order.OrderLines)
            .HasForeignKey(orderLine => orderLine.CustomerOrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}