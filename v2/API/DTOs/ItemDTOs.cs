namespace API.DTOs;

public record ItemResponse
{
    public required Guid ID { get; init; }
    public required string Description { get; init; }
    public required string Barcode { get; init; }
    public required string ModelNumber { get; init; }
    public required int CommodityCode { get; init; }
    public required double UnitWeight { get; init; }
    public required int CaseSize { get; init; }
    public required string SupplierSKU { get; init; }

    public required ItemAssortmentResponse Assortment { get; init; }
    public required ItemPackagingResponse Packaging { get; init; }
    public required ItemPreservationResponse Preservation { get; init; }
}

public record ItemRequest
{

}