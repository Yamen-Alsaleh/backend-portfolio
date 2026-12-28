using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Things.Data.Entities;

namespace Things.Data.Configurations;

public class StoreConfiguration : IEntityTypeConfiguration<Store>
{
    public void Configure(EntityTypeBuilder<Store> builder)
    {
        builder.ToTable("Store");

        builder.Property(store => store.Name).HasMaxLength(100);

        builder.Property(store => store.Latitude).HasPrecision(9, 6);
        builder.Property(store => store.Longitude).HasPrecision(9, 6);

        builder.Property(store => store.OpensAt).HasPrecision(0);
        builder.Property(store => store.ClosesAt).HasPrecision(0);

        builder.Property(store => store.DeliveryFee).HasPrecision(18, 3);
    }
}