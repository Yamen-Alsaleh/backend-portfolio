namespace Things.Data.Enums
{
    public enum CustomerOrderStatus : byte
    {
        Placed = 0,
        Accepted = 1,
        OnTheWay = 2,
        Delivered = 3,
        Declined = 4,
        Cancelled = 5
    }
}
