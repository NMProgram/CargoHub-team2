namespace API.Models;

public class User
{
    public int ID { get; init; }
    public string APIKey { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public ICollection<Role> Roles { get; init; } = [];
}