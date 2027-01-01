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

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        Result<TokenResponse> result = _service.Login(request);
        return result.Match<IActionResult>(Ok, Unauthorized);
    }
}