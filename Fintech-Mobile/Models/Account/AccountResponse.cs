namespace Fintech_Mobile.Models.Account;

public class AccountResponse
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string Currency { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public bool IsActive { get; set; }
}
