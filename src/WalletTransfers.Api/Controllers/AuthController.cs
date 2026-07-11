using Microsoft.AspNetCore.Mvc;

namespace WalletTransfers.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(TokenService tokenService) : ControllerBase
{
    [HttpPost("login")]
    public ActionResult<LoginResponse> Login(LoginRequest request)
    {
        if (!tokenService.IsValidCredentials(request.Username, request.Password))
        {
            return Unauthorized();
        }

        return Ok(new LoginResponse(tokenService.Create(request.Username)));
    }
}

public sealed record LoginRequest(string Username, string Password);

public sealed record LoginResponse(string AccessToken);
