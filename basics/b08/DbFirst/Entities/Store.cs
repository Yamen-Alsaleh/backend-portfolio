using System;
using System.Collections.Generic;

namespace DbFirst.Entities;

public partial class Store
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public byte Kind { get; set; }

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }

    public TimeOnly OpensAt { get; set; }

    public TimeOnly ClosesAt { get; set; }

    public bool IsAcceptingOrders { get; set; }

    public decimal DeliveryFee { get; set; }

    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();

    public virtual ICollection<CustomerOrder> CustomerOrders { get; set; } = new List<CustomerOrder>();

    public virtual ICollection<OptionGroup> OptionGroups { get; set; } = new List<OptionGroup>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
