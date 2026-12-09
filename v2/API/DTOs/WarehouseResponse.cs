namespace API.DTOs;

public record WarehouseResponse
{
    public required int ID { get; init; }
    public int AddressID { get; init; }
    public int ContactID { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }
}