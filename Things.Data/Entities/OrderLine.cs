namespace Things.Data.Entities;

public class OrderLine
{
    public int Id { get; set; }

    public int CustomerOrderId { get; set; }

    public string ProductName { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public string? Note { get; set; }

    public CustomerOrder CustomerOrder { get; set; } = null!;

    public ICollection<OrderLineOption> OrderLineOptions { get; set; } = new List<OrderLineOption>();
}
