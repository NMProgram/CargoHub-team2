namespace API.Models;

public class Item
{
    public int ID { get; init; }
    public int PackagingID { get; init; }
    public int PreservationID { get; init; }
    public int AssortmentID { get; init; }
    public int SupplierID { get; init; }
    public required string Description { get; init; }
    public required string Barcode { get; init; }
    public required string ModelNumber { get; init; }
    public int CommodityCode { get; init; }
    public double UnitWeight { get; init; }
    public int CaseSize { get; init; }
    public required string SupplierSKU { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public ItemAssortment Assortment { get; init; } = null!;
    public ItemPackaging Packaging { get; init; } = null!;
    public ItemPreservation Preservation { get; init; } = null!;
    public Supplier Supplier { get; init; } = null!;
    public Inventory Inventory { get; init; } = null!;

    public ICollection<Transfer> Transfers { get; init; } = [];
    public ICollection<Order> Orders { get; init; } = [];
    public ICollection<Shipment> Shipments { get; init; } = [];
}
