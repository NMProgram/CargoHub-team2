namespace API.DTOs;

using API.Models;
public class SupplierResponse
{
    public int ID { get; init; }
    public int AddressID { get; init; }
    public int ContactID { get; init; }
    public required string Name { get; init; }
    public required string Reference { get; init; }
    public ICollection<Item> Items { get; init; } = [];


}