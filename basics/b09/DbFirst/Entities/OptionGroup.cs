using System;
using System.Collections.Generic;

namespace DbFirst.Entities;

public partial class OptionGroup
{
    public int Id { get; set; }

    public int StoreId { get; set; }

    public string Name { get; set; } = null!;

    public byte MinSelectCount { get; set; }

    public byte MaxSelectCount { get; set; }

    public virtual ICollection<OptionItem> OptionItems { get; set; } = new List<OptionItem>();

    public virtual ICollection<ProductOptionGroup> ProductOptionGroups { get; set; } = new List<ProductOptionGroup>();

    public virtual Store Store { get; set; } = null!;
}
