namespace Fintech_Mobile.Models.Account;

public class CreateAccountRequest
{
    public long UserId { get; set; }
    public string Currency { get; set; } = "BRL";
    public decimal InitialBalance { get; set; } = 0;
}
