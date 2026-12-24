using System;
using System.Collections.Generic;

namespace DbFirst.Entities;

public partial class CartLineOption
{
    public int Id { get; set; }

    public int CartLineId { get; set; }

    public int OptionItemId { get; set; }

    public virtual CartLine CartLine { get; set; } = null!;

    public virtual OptionItem OptionItem { get; set; } = null!;
}
