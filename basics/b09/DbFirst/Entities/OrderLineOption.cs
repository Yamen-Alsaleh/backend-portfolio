using System;
using System.Collections.Generic;

namespace DbFirst.Entities;

public partial class OrderLineOption
{
    public int Id { get; set; }

    public int OrderLineId { get; set; }

    public string OptionName { get; set; } = null!;

    public decimal PriceDelta { get; set; }

    public virtual OrderLine OrderLine { get; set; } = null!;
}
