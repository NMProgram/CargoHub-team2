namespace API.Models;

public class User
{
    public Guid ID { get; init; }
    public string Name { get; init; } = string.Empty;
    public string APIKey { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public ICollection<Role> Roles { get; init; } = [];
}