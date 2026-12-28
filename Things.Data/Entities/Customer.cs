using Things.Data.Enums;

namespace Things.Data.Entities;

public class Customer
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public CustomerGender Gender { get; set; }

    public Cart? Cart { get; set; }

    public List<Address> Addresses { get; set; } = new List<Address>();

    public List<CustomerOrder> CustomerOrders { get; set; } = new List<CustomerOrder>();
}