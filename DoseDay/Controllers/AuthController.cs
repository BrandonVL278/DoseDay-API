using DoseDay.DTOs.Auth;
using DoseDay.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DoseDay.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequestDto request)
    {
        var (response, errors) = await _authService.RegisterAsync(request);

        if (response is null)
            return BadRequest(new { Errors = errors });

        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request)
    {
        var response = await _authService.LoginAsync(request);

        if (response is null)
        {
            return Unauthorized(new
            {
                Message = "Correo o contraseña incorrectos."
            });
        }

        return Ok(response);
    }
}