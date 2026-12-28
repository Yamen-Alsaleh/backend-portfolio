using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Things.Data.Entities;

namespace Things.Data.Configurations;

public class OptionGroupConfiguration : IEntityTypeConfiguration<OptionGroup>
{
    public void Configure(EntityTypeBuilder<OptionGroup> builder)
    {
        builder.ToTable("OptionGroup");

        builder.Property(optionGroup => optionGroup.Name).HasMaxLength(50);

        builder.HasOne(optionGroup => optionGroup.Store)
            .WithMany(store => store.OptionGroups)
            .HasForeignKey(optionGroup => optionGroup.StoreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}