namespace API.Services.Security;

using API.DTOs;

using Bogoware.Monads;

public interface IAuthService
{
    Result<TokenResponse> Login(LoginRequest request);
}
