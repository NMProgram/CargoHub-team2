using API.DTOs;
using API.Models;

namespace API.Factories;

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
        SupplierSKU = item.SupplierSKU
    };
}