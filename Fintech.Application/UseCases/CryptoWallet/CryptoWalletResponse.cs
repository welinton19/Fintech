namespace Fintech.Application.UseCases.CryptoWallet;

public class CryptoWalletResponse
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string Symbol { get; set; }
    public decimal Balance { get; set; }
    public string WalletAdress { get; set; }
    public DateOnly CreatedAt { get; set; }
}
