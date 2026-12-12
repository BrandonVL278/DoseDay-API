namespace DoseDay.DTOs.Auth;

public class AuthUserDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string TimeZoneId { get; set; } = string.Empty;
}