namespace API.Models;

public class Shipment
{
    public int ID { get; init; }
    public int OrderID { get; init; }
    public int StatusID { get; init; }
    public int MethodID { get; init; }
    public int PaymentTypeID { get; init; }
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
