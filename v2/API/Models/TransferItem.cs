namespace API.Models;

public class TransferItem
{
    public int TransferID { get; init; }
    public int ItemID { get; init; }
    public int Amount { get; init; }

    public Transfer Transfer { get; init; } = null!;
    public Item Item { get; init; } = null!;
}