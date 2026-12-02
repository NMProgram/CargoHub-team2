namespace API.Models;

public class Item
{
    public int ID { get; init; }
    public int PackagingID { get; init; }
    public int PreservationID { get; init; }
    public int AssortmentID { get; init; }
    public int SupplierID { get; init; }
    public string Description { get; init; } = string.Empty;
    public string Barcode { get; init; } = string.Empty;
    public string ModelNumber { get; init; } = string.Empty;
    public int CommodityCode { get; init; }
    public double UnitWeight { get; init; }
    public int CaseSize { get; init; }
    public string SupplierSKU { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public ItemAssortment Assortment { get; init; } = null!;
    public ItemPackaging Packaging { get; init; } = null!;
    public ItemPreservation Preservation { get; init; } = null!;
    public Supplier Supplier { get; init; } = null!;

    public ICollection<Location> Locations { get; init; } = [];
    public ICollection<Transfer> Transfers { get; init; } = [];
    public ICollection<Order> Orders { get; init; } = [];
    public ICollection<Shipment> Shipments { get; init; } = [];
}
