namespace Things.Data.Entities;

public class OptionGroup
{
    public int Id { get; set; }

    public int StoreId { get; set; }

    public string Name { get; set; } = null!;

    public byte MinSelectCount { get; set; }

    public byte MaxSelectCount { get; set; }

    public Store Store { get; set; } = null!;

    public ICollection<ProductOptionGroup> ProductOptionGroups { get; set; } = new List<ProductOptionGroup>();

    public ICollection<OptionItem> OptionItems { get; set; } = new List<OptionItem>();
}