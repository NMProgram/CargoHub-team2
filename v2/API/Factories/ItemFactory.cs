namespace API.Factories;

using API.DTOs;
using API.Models;

public static class ItemFactory
{
    public static ItemResponse ToResponse(Item item) => new ItemResponse
    {
        ID = item.ID,
        Description = item.Description,
        Barcode = item.Barcode,
        ModelNumber = item.ModelNumber,
        CommodityCode = item.CommodityCode,
        UnitWeight = item.UnitWeight,
        CaseSize = item.CaseSize,
        SupplierSKU = item.SupplierSKU,
        Assortment = ItemAssortmentFactory.ToResponse(item.Assortment),
        Packaging = ItemPackagingFactory.ToResponse(item.Packaging),
        Preservation = ItemPreservationFactory.ToResponse(item.Preservation)
    };

    public static Item SummerSprinkles => new Item
    {
        ID = Guid.NewGuid(),
        Description = "Jumbo Summer Sprinkles IJsjes 6 Stuks",
        Barcode = "4313291212776",
        ModelNumber = "VS-10414",
        CommodityCode = 6268604,
        UnitWeight = 0.336,
        CaseSize = 6,
        Assortment = ItemAssortmentFactory.BroodEnGebak,
        Packaging = ItemPackagingFactory.Multipack,
        Preservation = ItemPreservationFactory.Diepvries,
        SupplierSKU = "SKU-9642297",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow
    };

    public static Item KhaKaiSoep => new Item
    {
        ID = Guid.NewGuid(),
        Description = "Jumbo Tom Kha Kai Soep Verspakket 4-6 Personen",
        Barcode = "7411249035211",
        ModelNumber = "AO-12529",
        CommodityCode = 5164420,
        UnitWeight = 1.11,
        CaseSize = 12,
        Assortment = ItemAssortmentFactory.BierEnWijn,
        Packaging = ItemPackagingFactory.Single,
        Preservation = ItemPreservationFactory.Houdbaar,
        SupplierSKU = "SKU-7188397",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow
    };
}
