using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Things.Data.Entities;

namespace Things.Data.Configurations;

public class OptionItemConfiguration : IEntityTypeConfiguration<OptionItem>
{
    public void Configure(EntityTypeBuilder<OptionItem> builder)
    {
        builder.ToTable("OptionItem");

        builder.Property(optionItem => optionItem.Name).HasMaxLength(50);
        builder.Property(optionItem => optionItem.PriceDelta).HasPrecision(18, 3);

        builder.HasOne(optionItem => optionItem.OptionGroup)
            .WithMany(optionGroup => optionGroup.OptionItems)
            .HasForeignKey(optionItem => optionItem.OptionGroupId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}