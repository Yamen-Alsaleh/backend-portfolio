using System;
using System.Collections.Generic;

namespace DbFirst.Entities;

public partial class ProductOptionGroup
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int OptionGroupId { get; set; }

    public virtual OptionGroup OptionGroup { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
