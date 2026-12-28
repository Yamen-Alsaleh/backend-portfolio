using Things.Data.Enums;

namespace Things.Data.Entities;

public class Store
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public StoreKind Kind { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public TimeOnly OpensAt { get; set; }
    public TimeOnly ClosesAt { get; set; }
    public bool IsAcceptingOrders { get; set; }
    public decimal DeliveryFee { get; set; }
    public ICollection<Cart> Carts { get; set; } = new List<Cart>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<OptionGroup> OptionGroups { get; set; } = new List<OptionGroup>();
    public ICollection<CustomerOrder> CustomerOrders { get; set; } = new List<CustomerOrder>();
}