namespace API.Models;

public class ShippingMethod
{
    public int ID { get; init; }
    public required string Name { get; init; }
    public ICollection<Shipment> Shipments { get; init; } = [];
}
