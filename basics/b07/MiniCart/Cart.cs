namespace MiniCart
{
    public class Cart
    {
        public Store store { get; }
        public List<CartLine> Lines = new List<CartLine>();
        public Cart(Store store)
        {
            this.store = store;
        }
        public bool HasSoldOutProduct => Lines.Any(line => line.product.IsSoldOut);
        public void AddLine(CartLine line)
        {
            if (line.product.Store != store)
            {
                throw new ArgumentException("A cart holds products from one store only.");
            }
            if (line.product.IsSoldOut)
            {
                throw new ArgumentException($"{line.product.Name} is sold out.");
            }
            Lines.Add(line);
        }

        public decimal Subtotal => Lines.Sum(line => line.Amount);
        public decimal Total => Subtotal + store.DeliveryFee;   
    }
}
