using System.ComponentModel.DataAnnotations;

namespace DoseDay.DTOs.Auth;

public class RegisterRequestDto
{
    [Required, StringLength(50, MinimumLength = 3)]
    public string UserName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string Password { get; set; } = string.Empty;

    [Required, Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = string.Empty;

    public string TimeZoneId { get; set; } = "America/Mexico_City";
}