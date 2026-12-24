namespace DbFirst.Entities;

public partial class Product
{
    public bool IsCheap => Price < 2.000m;
}
