namespace API.Models;

public class UserRole
{
    public int UserID { get; init; }
    public int RoleID { get; init; }

    public User User { get; init; } = null!;
    public Role Role { get; init; } = null!;
}