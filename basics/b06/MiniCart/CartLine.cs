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
        decimal UnitPrice 
        {
            get
            {
                decimal totalPrice = product.Price;
                foreach (ProductOption option in Options)
                {
                    totalPrice += option.ExtraPrice;
                }
                return totalPrice;
            }
        }
        public decimal Amount => UnitPrice * Quantity;
        public string Describe()
        {
            string description = $"{Quantity} x {product.Name}";
            if (Options.Count > 0)
            {
                List<string> options = new List<string>();

                description += " (";
                foreach (ProductOption option in Options)
                {
                    options.Add($"{option.Name}");
                }
                description += string.Join(", ", options);
                description += $")";
            }
            return description;
        }
    }
}
