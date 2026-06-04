namespace Fintech.Application.UseCases.CryptoWallet;

public class CryptoWalletRequest
{
   
    public long UserId { get; set; }
    public string Symbol { get; set; }
    public decimal Balance { get; set; }
    public string WalletAdress { get; set; }
    public DateOnly CreatedAt { get; set; }

}
