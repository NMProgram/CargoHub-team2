namespace UnitTests.Controllers;

using API.Controllers;
using API.DTOs;
using API.Errors;
using API.Services.Security;

using Bogoware.Monads;

using Microsoft.AspNetCore.Mvc;

using Moq;

public class AuthControllerTests
{
    private readonly Mock<IAuthService> _service = new Mock<IAuthService>();

    [Fact]
    public void Login_Success_ReturnsOKWithToken()
    {
        // Setup
        TokenResponse exp = new TokenResponse { Token = "SOME_TOKEN" };

        _service.Setup(s => s.Login(It.IsAny<LoginRequest>()))
            .Returns(exp);

        // Given
        AuthController ctr = new AuthController(_service.Object);

        // When
        IActionResult result = ctr.Login(It.IsAny<LoginRequest>());

        // Then
        OkObjectResult response = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(exp, response.Value);
    }

    [Fact]
    public void Login_Failure_ReturnsUnauthorized()
    {
        // Setup
        Error err = new AuthError("Unauthorized");

        _service.Setup(s => s.Login(It.IsAny<LoginRequest>()))
            .Returns(Result.Failure<TokenResponse>(err));

        // Given
        AuthController ctr = new AuthController(_service.Object);

        // When
        IActionResult result = ctr.Login(It.IsAny<LoginRequest>());

        // Then
        var response = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.IsType<AuthError>(response.Value);
    }
}