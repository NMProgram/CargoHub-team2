namespace API.Models;

public class Order
{
    public int ID { get; init; }
    public int ClientID { get; init; }
    public int ShipToClientID { get; init; }
    public int BillToClientID { get; init; }
    public int WarehouseID { get; init; }
    public bool IsShipped { get; init; }
    public DateTimeOffset OrderDate { get; init; }
    public DateTimeOffset RequestDate { get; init; }
    public required string CustomerPONumber { get; init; }
    public string? ShippingNotes { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public Client Client { get; init; } = null!;
    public Client ShipToClient { get; init; } = null!;
    public Client BillToClient { get; init; } = null!;
    public Warehouse Warehouse { get; init; } = null!;

    public ICollection<Shipment> Shipments { get; init; } = [];
    public ICollection<Item> Items { get; init; } = [];
    public ICollection<OrderItem> OrderItems { get; init; } = [];
}