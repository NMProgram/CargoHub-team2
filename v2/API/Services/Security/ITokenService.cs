namespace API.Services.Security;

using API.Models;

public interface ITokenService
{
    string CreateToken(User user);
}
