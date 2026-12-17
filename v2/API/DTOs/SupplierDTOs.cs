namespace API.DTOs;

using API.Models;
public class SupplierResponse
{
    public int ID { get; init; }
    public required AddressResponse Address { get; init; }
    public required ContactResponse Contact { get; init; }
    public required string Name { get; init; }
    public required string Reference { get; init; }
    public ICollection<ItemResponse> Items { get; init; } = [];


}

public record SupplierRequest
{

}