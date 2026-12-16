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

        public decimal Subtotal
        {
            get
            {
                decimal subtotal = 0;
                foreach (CartLine line in Lines)
                {
                    subtotal += line.Amount;
                }
                return subtotal;
            }
        }
        public decimal Total => Subtotal + store.DeliveryFee;   
    }
}
