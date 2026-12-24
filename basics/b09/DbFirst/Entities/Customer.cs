using System;
using System.Collections.Generic;

namespace DbFirst.Entities;

public partial class Customer
{
    public int Id { get; set; }

    public string Phone { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public byte Gender { get; set; }

    public virtual Cart? Cart { get; set; }

    public virtual ICollection<CustomerAddress> CustomerAddresses { get; set; } = new List<CustomerAddress>();

    public virtual ICollection<CustomerOrder> CustomerOrders { get; set; } = new List<CustomerOrder>();
}
