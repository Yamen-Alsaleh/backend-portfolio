namespace MiniCart
{
    public class DeliveryFeeLine : IReceiptLine
    {
        private readonly Store _store;
        public DeliveryFeeLine(Store store)
        {
            _store = store;
        }

        string IReceiptLine.Describe()
        {
            return $"Delivery fee of {_store.Name}";
        }

        decimal IReceiptLine.Amount => _store.DeliveryFee;
    }
}
