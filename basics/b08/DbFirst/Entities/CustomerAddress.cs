using System;
using System.Collections.Generic;

namespace DbFirst.Entities;

public partial class CustomerAddress
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }

    public string City { get; set; } = null!;

    public string Area { get; set; } = null!;

    public string Street { get; set; } = null!;

    public string BuildingNo { get; set; } = null!;

    public string? FloorNo { get; set; }

    public string? DriverNote { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<CustomerOrder> CustomerOrders { get; set; } = new List<CustomerOrder>();
}
