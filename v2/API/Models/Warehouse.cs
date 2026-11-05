namespace API.Models;

public class Warehouse
{
    public int ID { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Code { get; init; } = string.Empty;
    public Address Address { get; init; } = new Address();
    public Contact Contact { get; init; } = new Contact();
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}