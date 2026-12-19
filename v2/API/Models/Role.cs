namespace API.Models;

public class Role
{
    public Guid ID { get; init; }
    public string Name { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public ICollection<User> Users { get; init; } = [];
}