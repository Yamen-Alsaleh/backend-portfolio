namespace MiniCart
{
    public class Store
    {
        public string Name { get;}
        public decimal DeliveryFee { get;}

        public Store(string name, decimal deliveryFee)
        {
            Name = name;
            DeliveryFee = deliveryFee;
        }
    }
}
