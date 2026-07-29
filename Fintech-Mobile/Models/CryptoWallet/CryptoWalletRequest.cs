namespace Fintech_Mobile.Models.CryptoWallet;

public class CryptoWalletRequest
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public string WalletAddress { get; set; } = string.Empty;
}
