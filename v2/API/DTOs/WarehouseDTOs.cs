namespace API.DTOs;

using System.ComponentModel.DataAnnotations;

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
    [Required]
    [RegularExpression(@"^[A-Z]{3}-[A-Z]{3}$")]
    public required string Code { get; init; }

    [Required]
    [MinLength(3)]
    public required string Name { get; init; }

    public required Guid AddressID { get; init; }

    public required Guid ContactID { get; init; }
}

