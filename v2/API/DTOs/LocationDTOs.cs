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
    public required Guid WarehouseID { get; init; }

    [RegularExpression(@"^[A-Z]{3}-[A-Z]{3}-[A-Z]\d{2}-[A-Z]\d-[A-Z]\d$")]
    public required string Code { get; init; }
    public required string Name { get; init; }
}