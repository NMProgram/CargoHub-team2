namespace API.Factories;

using API.DTOs;
using API.Models;

public static class OrderFactory
{
    public static OrderResponse ToResponse(Order order) => new OrderResponse
    {
        ID = order.ID,
        ClientID = order.ClientID,
        ShipToClientID = order.ShipToClientID,
        BillToClientID = order.BillToClientID,
        WarehouseID = order.WarehouseID,
        IsShipped = order.IsShipped,
        OrderDate = order.OrderDate,
        RequestDate = order.RequestDate,
        CustomerPONumber = order.CustomerPONumber,
        ShippingNotes = order.ShippingNotes
    };

    public static Order ExampleOrder1 => new Order
    {
        ID = Guid.NewGuid(),
        ClientID = Guid.NewGuid(),
        ShipToClientID = Guid.NewGuid(),
        BillToClientID = Guid.NewGuid(),
        IsShipped = false,
        OrderDate = DateTimeOffset.UtcNow,
        RequestDate = DateTimeOffset.UtcNow.AddDays(3),
        CustomerPONumber = "01",
        ShippingNotes = "Example notes for the shipment",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow
    };

    public static Order ExampleOrder2 => new Order
    {
        ID = Guid.NewGuid(),
        ClientID = Guid.NewGuid(),
        ShipToClientID = Guid.NewGuid(),
        BillToClientID = Guid.NewGuid(),
        IsShipped = false,
        OrderDate = DateTimeOffset.UtcNow,
        RequestDate = DateTimeOffset.UtcNow.AddDays(4),
        CustomerPONumber = "02",
        ShippingNotes = "Some shipping notes",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow
    };
}