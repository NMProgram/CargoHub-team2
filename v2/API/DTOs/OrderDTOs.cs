namespace API.DTOs;

public record OrderResponse
{
    public required Guid ID { get; init; }
    public Guid ClientID { get; init; }
    public Guid ShipToClientID { get; init; }
    public Guid BillToClientID { get; init; }
    public Guid WarehouseID { get; init; }
    public bool IsShipped { get; init; }
    public DateTimeOffset OrderDate { get; init; }
    public DateTimeOffset RequestDate { get; init; }
    public required string CustomerPONumber { get; init; }
    public string? ShippingNotes { get; init; }
    public ICollection<ItemResponse> Items { get; init; } = [];
    public ICollection<OrderItemResponse> OrderItems { get; init; } = [];

}

public record OrderRequest
{


}