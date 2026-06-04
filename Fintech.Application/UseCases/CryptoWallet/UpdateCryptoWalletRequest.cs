namespace Fintech.Application.UseCases.CryptoWallet;

public class UpdateCryptoWalletRequest
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public decimal Balance { get; set; }
    public string WalletAdress { get; set; }
}
