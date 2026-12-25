namespace API.DTOs;

using System.ComponentModel.DataAnnotations;

public record LocationResponse
{
    public required Guid ID { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }
}

public record LocationRequest
{
    [Required]
    public required Guid WarehouseID { get; init; }

    [Required]
    [RegularExpression(@"^[A-Z]{3}-[A-Z]{3}-[A-Z]\d+-[A-Z]\d+-[A-Z]\d+$", ErrorMessage = "Location Codes must match the pattern XXX-XXX-X0+-X0+-X0+.")]
    public required string Code { get; init; }

    [Required]
    [RegularExpression(@"^Zone [A-Z] Aisle \d+ Rack \d+ Bin \d+$", ErrorMessage = "Location Names must match the pattern Zone X Aisle 0+ Rack 0+ Bin 0+.")]
    public required string Name { get; init; }
}