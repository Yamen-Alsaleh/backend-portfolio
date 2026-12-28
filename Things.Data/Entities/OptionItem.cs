namespace Things.Data.Entities;
public class OptionItem
{
    public int Id { get; set; }

    public int OptionGroupId { get; set; }

    public string Name { get; set; } = null!;

    public decimal PriceDelta { get; set; }
    public OptionGroup OptionGroup { get; set; } = null!;

    public ICollection<CartLineOption> CartLineOptions { get; set; } = new List<CartLineOption>();
}