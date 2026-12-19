namespace API.Factories;

using API.DTOs;
using API.Models;

public static class OrderItemFactory
{
    public static OrderItemResponse ToResponse(OrderItem orderitem) => new OrderItemResponse
    {
        OrderID = orderitem.OrderID,
        ItemID = orderitem.ItemID,
        Amount = orderitem.Amount,
        UnitPrice = orderitem.UnitPrice,
        Item = ItemFactory.ToResponse(orderitem.Item)
    };

    public static OrderItem ExampleOrderItem1 => new OrderItem
    {
        Amount = 20,
        UnitPrice = 12.99,
        Order = OrderFactory.ExampleOrder1,
        Item = ItemFactory.SummerSprinkles
    };
    public static OrderItem ExampleOrderItem2 => new OrderItem
    {
        Amount = 60,
        UnitPrice = 3.99,
        Order = OrderFactory.ExampleOrder2,
        Item = ItemFactory.KhaKaiSoep
    };
}