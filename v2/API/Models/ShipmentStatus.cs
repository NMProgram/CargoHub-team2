namespace API.Models;

public class ShipmentStatus
{
    public Guid ID { get; init; }
    public required string Name { get; init; }
    public ICollection<Shipment> Shipments { get; init; } = [];
}