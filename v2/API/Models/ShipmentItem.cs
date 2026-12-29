namespace API.Models;

public class ShipmentItem
{
    public Guid ShipmentID { get; init; }
    public Guid ItemID { get; init; }
    public int Amount { get; init; }
}