using Org.BouncyCastle.Bcpg.OpenPgp;

namespace Fintech.Application.UseCases.CryptoWallet;

public class CreateCryptoWalletRequest
{
    public long UserId { get; set; }
    public decimal InitialBalance { get; set; }
    public string Currency { get; set; }
    public string WalletAddress { get; set; }
    public byte[] Key { get; set; }
    public byte[] PrivateKey { get; set; }
    public DateOnly CreatedAt { get; set; }
}