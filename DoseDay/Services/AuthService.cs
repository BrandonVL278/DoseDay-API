using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DoseDay.DTOs.Auth;
using DoseDay.Models;
using DoseDay.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace DoseDay.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _configuration = configuration;
    }

    public async Task<(AuthResponseDto? Response, IEnumerable<string> Errors)>
        RegisterAsync(RegisterRequestDto request)
    {
        var user = new ApplicationUser
        {
            UserName = request.UserName.Trim(),
            Email = request.Email.Trim(),
            TimeZoneId = string.IsNullOrWhiteSpace(request.TimeZoneId)
                ? "America/Mexico_City"
                : request.TimeZoneId.Trim()
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(error => error.Description);
            return (null, errors);
        }

        return (CreateAuthResponse(user), []);
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email.Trim());

        if (user is null)
            return null;

        var passwordIsValid =
            await _userManager.CheckPasswordAsync(user, request.Password);

        if (!passwordIsValid)
            return null;

        return CreateAuthResponse(user);
    }

    private AuthResponseDto CreateAuthResponse(ApplicationUser user)
    {
        var jwtSection = _configuration.GetSection("Jwt");

        var key = jwtSection["Key"]
            ?? throw new InvalidOperationException(
                "No se encontró Jwt:Key en la configuración.");

        var issuer = jwtSection["Issuer"]
            ?? throw new InvalidOperationException(
                "No se encontró Jwt:Issuer en la configuración.");

        var audience = jwtSection["Audience"]
            ?? throw new InvalidOperationException(
                "No se encontró Jwt:Audience en la configuración.");

        if (!double.TryParse(
                jwtSection["ExpiresInMinutes"],
                out var expiresInMinutes))
        {
            throw new InvalidOperationException(
                "Jwt:ExpiresInMinutes no es válido.");
        }

        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(expiresInMinutes);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
            new Claim(ClaimTypes.Email, user.Email ?? string.Empty)
        };

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(key));

        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(jwt),
            ExpiresAt = expiresAt,
            User = new AuthUserDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                UserName = user.UserName ?? string.Empty,
                TimeZoneId = user.TimeZoneId
            }
        };
    }
}