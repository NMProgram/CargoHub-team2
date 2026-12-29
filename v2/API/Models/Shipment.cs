namespace API.Models;

public class Shipment
{
    public Guid ID { get; init; }
    public Guid OrderID { get; init; }
    public Guid StatusID { get; init; }
    public Guid MethodID { get; init; }
    public Guid PaymentTypeID { get; init; }
    public DateTimeOffset TimeShipped { get; init; }
    public bool IsIncoming { get; init; }
    public required string CarrierName { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public Order Order { get; init; } = null!;
    public ShipmentStatus Status { get; init; } = null!;
    public ShippingMethod Method { get; init; } = null!;
    public PaymentType PaymentType { get; init; } = null!;

    public ICollection<Item> Items { get; init; } = [];
}
