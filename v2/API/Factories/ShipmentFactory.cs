namespace API.Factories;

using API.DTOs;
using API.Models;

public static class ShipmentFactory
{
    public static ShipmentResponse ToResponse(Shipment shipment) => new ShipmentResponse
    {
        ID = shipment.ID,
        TimeShipped = shipment.TimeShipped,
        IsIncoming = shipment.IsIncoming,
        CarrierName = shipment.CarrierName,
        Order = OrderFactory.ToResponse(shipment.Order),
        Status = new ShipmentStatusResponse { Name = shipment.Status.Name },
        Method = new ShippingMethodResponse { Name = shipment.Method.Name },
        PaymentType = new PaymentTypeResponse { Name = shipment.PaymentType.Name },
        Items = [.. shipment.Items.Select(ItemFactory.ToResponse)],
    };

    public static Shipment ExampleShipment1 => new Shipment
    {
        ID = 1,
        OrderID = 1,
        StatusID = 1,
        MethodID = 1,
        PaymentTypeID = 1,
        TimeShipped = DateTimeOffset.UnixEpoch,
        IsIncoming = false,
        CarrierName = "PostNL",
        Order = OrderFactory.ExampleOrder1,
        Status = new ShipmentStatus { ID = 1, Name = "Delivered" },
        Method = new ShippingMethod { ID = 1, Name = "Express" },
        PaymentType = new PaymentType { ID = 1, Name = "Automated" },
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow,
    };

    public static Shipment ExampleShipment2 => new Shipment
    {
        ID = 2,
        OrderID = 2,
        StatusID = 2,
        MethodID = 2,
        PaymentTypeID = 2,
        TimeShipped = DateTimeOffset.UnixEpoch,
        IsIncoming = true,
        CarrierName = "DHL",
        Order = OrderFactory.ExampleOrder2,
        Status = new ShipmentStatus { ID = 2, Name = "Delivered" },
        Method = new ShippingMethod { ID = 2, Name = "Standard" },
        PaymentType = new PaymentType { ID = 2, Name = "Manual" },
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow,
    };
}