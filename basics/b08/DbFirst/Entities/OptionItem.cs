using System;
using System.Collections.Generic;

namespace DbFirst.Entities;

public partial class OptionItem
{
    public int Id { get; set; }

    public int OptionGroupId { get; set; }

    public string Name { get; set; } = null!;

    public decimal PriceDelta { get; set; }

    public virtual ICollection<CartLineOption> CartLineOptions { get; set; } = new List<CartLineOption>();

    public virtual OptionGroup OptionGroup { get; set; } = null!;
}
