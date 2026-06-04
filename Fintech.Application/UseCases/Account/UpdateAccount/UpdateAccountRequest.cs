namespace Fintech.Application.UseCases.Account.UpdateAccount;

public class UpdateAccountRequest
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string Currency { get; set; }
    public decimal Balance { get; set; }
    public bool IsActived { get; set; }
}
