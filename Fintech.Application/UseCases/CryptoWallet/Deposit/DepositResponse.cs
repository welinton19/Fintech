namespace Fintech.Application.UseCases.CryptoWallet.Deposit;

public class DepositResponse
{
    public long UserId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
}
