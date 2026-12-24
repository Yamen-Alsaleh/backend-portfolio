using System;
using System.Collections.Generic;

namespace DbFirst.Entities;

public partial class Cart
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public int? StoreId { get; set; }

    public virtual ICollection<CartLine> CartLines { get; set; } = new List<CartLine>();

    public virtual Customer Customer { get; set; } = null!;

    public virtual Store? Store { get; set; }
}
