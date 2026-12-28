namespace Things.Data.Entities;

public class ProductOptionGroup
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int OptionGroupId { get; set; }

    public Product Product { get; set; } = null!;

    public OptionGroup OptionGroup { get; set; } = null!;
}