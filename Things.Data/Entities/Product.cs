namespace Things.Data.Entities;

public class Product
{
    public int Id { get; set; }

    public int StoreId { get; set; }

    public string SectionName { get; set; } = null!;

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public bool IsSoldOut { get; set; }

    public bool IsActive { get; set; }

    public Store Store { get; set; } = null!;

    public ICollection<ProductOptionGroup> ProductOptionGroups { get; set; } = new List<ProductOptionGroup>();

    public ICollection<CartLine> CartLines { get; set; } = new List<CartLine>();
}