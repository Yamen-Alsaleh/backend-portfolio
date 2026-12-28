namespace Things.Data.Entities;

public class CartLine
{
    public int Id { get; set; }

    public int CartId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public string? Note { get; set; }

    public Cart Cart { get; set; } = null!;

    public ICollection<CartLineOption> CartLineOptions { get; set; } = new List<CartLineOption>();

    public Product Product { get; set; } = null!;
}
