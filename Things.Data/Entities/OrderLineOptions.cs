namespace Things.Data.Entities;

public class OrderLineOption
{
    public int Id { get; set; }

    public int OrderLineId { get; set; }

    public string OptionName { get; set; } = null!;

    public decimal PriceDelta { get; set; }

    public OrderLine OrderLine { get; set; } = null!;
}