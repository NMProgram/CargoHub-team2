namespace API.DTOs;

public record WarehouseResponse
{
    public required int ID { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }

    public AddressResponse Address { get; init; }
    public ContactResponse Contact { get; init; }
}