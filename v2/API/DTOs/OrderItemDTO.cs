namespace API.DTOs;

using API.Models;

public record OrderItemResponse
{
    public int OrderID {get; init;}
    public int ItemID {get; init;}
    public int Amount {get; init;}
    public double UnitPrice {get; init;}
    public ItemResponse Item {get; init;} = null!;
}