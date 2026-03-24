using Microsoft.AspNetCore.Mvc;
using PhoneStoreApi.DTOs.Auth;
using PhoneStoreApi.Models;
using PhoneStoreApi.Services;

namespace PhoneStoreApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        try
        {
            var user = await _auth.RegisterAsync(request);
            return CreatedAtAction(nameof(Register), new { id = user.Id }, new { user.Id, user.Username, user.Role });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var authResult = await _auth.LoginAsync(request);
        if (authResult == null)
            return Unauthorized(new { message = "Invalid credentials." });

        return Ok(authResult);
    }
}
