namespace MiniCart
{
    public class CartLine : IReceiptLine
    {
        public Product product { get; }
        public int Quantity { get;}
        public string? note { get; }
        public CartLine(Product product, int quantity, string? note)
        {
            this.product = product;
            this.note = note;
            if (quantity < 1)
            {
                throw new ArgumentException("Quantity must be greater than zero.");
            }
            Quantity = quantity;
        }
        public List<ProductOption> Options { get; } = new List<ProductOption>();
        decimal UnitPrice => product.Price + Options.Sum(option => option.ExtraPrice);
        public decimal Amount => UnitPrice * Quantity;
        public string Describe()
        {
            string description = $"{Quantity} x {product.Name}";
            if (Options.Count > 0)
            {

                description += " (";
                List<string> options = Options.Select(option => option.Name).ToList();
                description += string.Join(", ", options);
                description += $")";
            }
            return description;
        }
    }
}
