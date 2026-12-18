namespace MiniCart
{
    public class ProductOption
    {
        public string Name { get; }
        public decimal ExtraPrice { get; }

        public ProductOption(string name, decimal extraPrice)
        {
            Name = name;
            ExtraPrice = extraPrice;
        }
    }
}
