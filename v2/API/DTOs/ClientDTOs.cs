namespace API.DTOs;

using System.ComponentModel.DataAnnotations;

public record ClientResponse
{
    public Guid ID { get; init; }
    public Guid AddressID { get; init; }
    public Guid ContactID { get; init; }
    public required string Name { get; init; }
}

public record ClientRequest
{
    public required Guid AddressID { get; init; }
    public required Guid ContactID { get; init; }

    [Required]
    [RegularExpression(@"[^ \d]+ [^ \d]+ .+")]
    public required string Name { get; init; }
}