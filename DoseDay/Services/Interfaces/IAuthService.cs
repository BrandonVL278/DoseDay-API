using DoseDay.DTOs.Auth;

namespace DoseDay.Services.Interfaces;

public interface IAuthService
{
    Task<(AuthResponseDto? Response, IEnumerable<string> Errors)>
        RegisterAsync(RegisterRequestDto request);

    Task<AuthResponseDto?> LoginAsync(LoginRequestDto request);
}