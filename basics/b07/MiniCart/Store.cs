namespace MiniCart
{
    public class Store
    {
        

        public string Name { get;}
        public decimal DeliveryFee { get;}
        public bool IsPaused { get; set; }
        public StoreType Type { get;}
        public TimeOnly CloseAt { get; }
        public TimeOnly OpensAt { get; }
        public Store(string name, StoreType type, decimal deliveryFee, TimeOnly opensAt, TimeOnly closeAt)
        {
            Name = name;
            DeliveryFee = deliveryFee;
            Type = type;
            CloseAt = closeAt;
            OpensAt = opensAt;
        }
        public bool IsOpen (TimeOnly time) => time >= OpensAt && time <= CloseAt;
    }
}
