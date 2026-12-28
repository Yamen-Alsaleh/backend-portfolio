using Things.Data.Enums;

namespace Things.Data.Entities;
public class Address
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string City { get; set; } = null!;

    public string Area { get; set; } = null!;

    public string Street { get; set; } = null!;

    public string BuildingNo { get; set; } = null!;

    public string? Floor { get; set; }

    public string? DriverNote { get; set; }

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }

    public Customer Customer { get; set; } = null!;

    public List<CustomerOrder> CustomerOrders { get; set; } = new List<CustomerOrder>();
}