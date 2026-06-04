namespace Fintech.Application.UseCases.Account.GetAccount;

public class GetAccountResponse
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string Currency { get; set; }
    public decimal Balance { get; set; }
    public bool IsActived { get; set; }
    public DateOnly CrateCount { get; set; }
}
