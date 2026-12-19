namespace API.DTOs;

public record WarehouseResponse
{
    public required Guid ID { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }

    public required AddressResponse Address { get; init; }
    public required ContactResponse Contact { get; init; }

    public required ICollection<LocationResponse> Locations { get; init; }
}

public record WarehouseRequest
{

}