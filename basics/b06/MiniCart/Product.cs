namespace MiniCart;

public class Product
{
    public Store Store { get; }
    public string Name { get; }
    public decimal Price { get; set; }
    public bool IsSoldOut { get; set; }
    public Product(Store store, string name, decimal price)
    {
        Store = store;
        Name = name;
        Price = price;
    }

    public string Describe()
    {
        return $"{Name}: {Price}";
    }
}
