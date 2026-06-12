namespace Fintech.Application.UseCases.CryptoWallet.Deposit;

public class DepositRequest
{
    public long WalletId { get; set; }
    public decimal Amount { get; set; }
    public decimal Balance { get; set; }
   public string Currency { get; set; }
    public string Symbol { get; set; }

}
