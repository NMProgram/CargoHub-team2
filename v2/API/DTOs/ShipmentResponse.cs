namespace API.DTOs;

public record ShipmentResponse
{
    public int ID { get; init; }
    public DateTimeOffset TimeShipped { get; init; }
    public bool IsIncoming { get; init; }
    public required string CarrierName { get; init; }

    public OrderResponse Order { get; init; } = null!;
    public string Status { get; init; } = null!;
    public string Method { get; init; } = null!;
    public string PaymentType { get; init; } = null!;

    public ICollection<ItemResponse> Items { get; init; } = [];
}
