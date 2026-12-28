using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Things.Data.Entities;

namespace Things.Data.Configurations;

public class DriverConfiguration : IEntityTypeConfiguration<Driver>
{
    public void Configure(EntityTypeBuilder<Driver> builder)
    {
        builder.ToTable("Driver");

        builder.Property(driver => driver.FirstName).HasMaxLength(50);
        builder.Property(driver => driver.LastName).HasMaxLength(50);

        builder.Property(driver => driver.Phone)
            .HasMaxLength(15)
            .IsUnicode(false);
    }
}