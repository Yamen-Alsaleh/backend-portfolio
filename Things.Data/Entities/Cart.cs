namespace Things.Data.Entities;

public class Cart
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public int? StoreId { get; set; }

    public ICollection<CartLine> CartLines { get; set; } = new List<CartLine>();

    public Customer Customer { get; set; } = null!;

    public Store? Store { get; set; }
}
