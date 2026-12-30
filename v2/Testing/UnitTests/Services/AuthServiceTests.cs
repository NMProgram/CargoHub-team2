namespace UnitTests.Services;

using API.DTOs;
using API.Errors;
using API.Models;
using API.Repositories;
using API.Services.Security;

using Bogoware.Monads;

using Moq;

public class AuthServiceTests
{
    private readonly Mock<ITokenService> _tokenService = new Mock<ITokenService>();
    private readonly Mock<IHashService> _hasher = new Mock<IHashService>();
    private readonly Mock<IRepository<User>> _repo = new Mock<IRepository<User>>();

    [Fact]
    public void Login_UserWithAPIKeyFound_ReturnsSuccessWithToken()
    {
        // Setup
        LoginRequest req = new LoginRequest { Name = "Name", APIKey = "TEST_API_KEY" };
        TokenResponse exp = new TokenResponse { Token = "Some Token" };

        User user = new User { APIKey = req.APIKey };

        _repo.Setup(r => r.FindFirst(u => u.Name == req.Name, u => u.Roles))
            .Returns(user)
            .Verifiable();

        _hasher.Setup(h => h.VerifyHash(req.APIKey, user.APIKey))
            .Returns(true)
            .Verifiable();

        _tokenService.Setup(s => s.CreateToken(user))
            .Returns(exp.Token);

        // Given
        AuthService service = new AuthService(_repo.Object, _tokenService.Object, _hasher.Object);

        // When
        Result<TokenResponse> result = service.Login(req);

        // Then
        Assert.True(result.IsSuccess);
        Assert.Equal(exp, result.Value);
        _hasher.Verify();
    }

    [Fact]
    public void Login_UserFoundWithInvalidAPIKey_ReturnsFailureWithUnauthorized()
    {
        // Setup
        LoginRequest req = new LoginRequest { Name = "Name", APIKey = "NOT_VALID_API_KEY" };
        User user = new User { Name = req.Name, APIKey = req.APIKey };

        _repo.Setup(r => r.FindFirst(u => u.Name == req.Name))
            .Returns(user);

        _hasher.Setup(h => h.VerifyHash(req.APIKey, user.APIKey))
            .Returns(false)
            .Verifiable();

        // Given
        AuthService service = new AuthService(_repo.Object, _tokenService.Object, _hasher.Object);

        // When
        Result<TokenResponse> result = service.Login(req);

        // Then
        Assert.False(result.IsSuccess);
        Assert.IsType<AuthError>(result.Error);
        _tokenService.Verify(s => s.CreateToken(It.IsAny<User>()), Times.Never());
    }

    [Fact]
    public void Login_NameNotFound_ReturnsFailureWithUnauthorized()
    {
        // Setup
        LoginRequest req = new LoginRequest { Name = "NOT_FOUND", APIKey = "NOT_VALID_API_KEY" };
        User user = new User { Name = req.Name, APIKey = req.APIKey };

        _repo.Setup(r => r.FindFirst(u => u.Name == req.Name))
            .Returns(default(User));

        // Given
        AuthService service = new AuthService(_repo.Object, _tokenService.Object, _hasher.Object);

        // When
        Result<TokenResponse> result = service.Login(req);

        // Then
        Assert.False(result.IsSuccess);
        Assert.IsType<AuthError>(result.Error);
    }
}