namespace API.Models;

public class UserRole
{
    public Guid UserID { get; init; }
    public Guid RoleID { get; init; }

    public User User { get; init; } = null!;
    public Role Role { get; init; } = null!;
}