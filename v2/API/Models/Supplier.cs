namespace API.Models;

public class Supplier
{
    public int ID { get; init; }
    public int AddressID { get; init; }
    public int ContactID { get; init; }
    public required string Name { get; init; }
    public required string Reference { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }

    public Address Address { get; init; } = null!;
    public ICollection<Contact> Contacts { get; init; } = [];
}