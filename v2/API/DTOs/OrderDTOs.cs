namespace API.DTOs;

public record OrderResponse
{
    public required int ID { get; init; }
    public int ClientID { get; init; }
    public int ShipToClientID { get; init; }
    public int BillToClientID { get; init; }
    public int WarehouseID { get; init; }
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