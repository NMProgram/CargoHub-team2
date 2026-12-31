namespace API.Controllers;

using API.DTOs;
using API.Services.Security;

using Bogoware.Monads;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    /// <summary>
    /// Creates a token given a login request.
    /// </summary>
    /// <remarks>
    /// The token must be provided in the Authorization header on every request:
    /// <code>
    ///     GET /api/warehouses
    ///     Authorization: Bearer ${TOKEN}
    /// </code>
    /// </remarks>
    /// <param name="request">The login request.</param>
    /// <returns>The created token.</returns>
    /// <response code="200">Returns the created token.</response>
    /// <response code="401">If the login failed.</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesErrorResponseType(typeof(Error))]
    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        Result<TokenResponse> result = _service.Login(request);
        return result.Match<IActionResult>(Ok, Unauthorized);
    }
}