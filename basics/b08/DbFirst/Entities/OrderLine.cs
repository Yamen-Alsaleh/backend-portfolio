using System;
using System.Collections.Generic;

namespace DbFirst.Entities;

public partial class OrderLine
{
    public int Id { get; set; }

    public int CustomerOrderId { get; set; }

    public string ProductName { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public string? Note { get; set; }

    public virtual CustomerOrder CustomerOrder { get; set; } = null!;

    public virtual ICollection<OrderLineOption> OrderLineOptions { get; set; } = new List<OrderLineOption>();
}
