namespace API.Services.Security;

using API.DTOs;
using API.Errors;
using API.Models;
using API.Repositories;

using Bogoware.Monads;

public class AuthService : IAuthService
{
    private readonly IRepository<User> _repo;
    private readonly ITokenService _tokenService;
    private readonly IHashService _hasher;

    public AuthService(IRepository<User> repo, ITokenService tokenService, IHashService hasher)
    {
        _repo = repo;
        _tokenService = tokenService;
        _hasher = hasher;
    }

    public Result<TokenResponse> Login(LoginRequest request)
    {
        Result<TokenResponse> Failure() => Result.Failure<TokenResponse>(new AuthError("Authentication failed."));

        Result<TokenResponse> Verify(User user)
        {
            bool verified = _hasher.VerifyHash(request.APIKey, user.APIKey);
            if (!verified)
            {
                return Failure();
            }

            return new TokenResponse { Token = _tokenService.CreateToken(user) };
        }

        Maybe<User> user = _repo.FindFirst(u => u.Name == request.Name, u => u.Roles);

        return user.Match(Verify, Failure);
    }
}