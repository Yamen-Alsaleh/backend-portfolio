using System;
using System.Collections.Generic;

namespace DbFirst.Entities;

public partial class CartLine
{
    public int Id { get; set; }

    public int CartId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public string? Note { get; set; }

    public virtual Cart Cart { get; set; } = null!;

    public virtual ICollection<CartLineOption> CartLineOptions { get; set; } = new List<CartLineOption>();

    public virtual Product Product { get; set; } = null!;
}
