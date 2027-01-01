namespace API.Models;

public class TransferItem
{
    public Guid TransferID { get; init; }
    public Guid ItemID { get; init; }
    public int Amount { get; init; }

    public Transfer Transfer { get; init; } = null!;
    public Item Item { get; init; } = null!;
}