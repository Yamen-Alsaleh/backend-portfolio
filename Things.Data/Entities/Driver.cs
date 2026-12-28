namespace Things.Data.Entities;
public class Driver
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public ICollection<CustomerOrder> CustomerOrders { get; set; } = new List<CustomerOrder>();
}
