using System;
using System.Collections.Generic;

namespace DbFirst.Entities;

public partial class CustomerOrder
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public int StoreId { get; set; }

    public int DeliveryAddressId { get; set; }

    public int? DriverId { get; set; }

    public string? OrderNote { get; set; }

    public byte PaymentMethod { get; set; }

    public byte Status { get; set; }

    public decimal DeliveryFee { get; set; }

    public DateTime PlacedAtUtc { get; set; }

    public DateTime? AcceptedAtUtc { get; set; }

    public DateTime? PickedUpAtUtc { get; set; }

    public DateTime? DeliveredAtUtc { get; set; }

    public DateTime? ClosedAtUtc { get; set; }

    public string? CloseReason { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual CustomerAddress DeliveryAddress { get; set; } = null!;

    public virtual Driver? Driver { get; set; }

    public virtual ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();

    public virtual Store Store { get; set; } = null!;
}
