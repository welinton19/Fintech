namespace Fintech_Mobile.Models.Auth;

public class LoginResponse
{
    public string? Token { get; set; }
    public long UserId { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public DateOnly ExpiresAt { get; set; }
}
