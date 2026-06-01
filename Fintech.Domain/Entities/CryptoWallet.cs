using System.Reflection.Metadata;

namespace Fintech.Domain.Entities;

public class CryptoWallet
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string Symbol { get; set; }
    public decimal Balance { get; set; }
    public string WalletAdress { get; set; }
    public DateOnly CreatedAt { get; set; }
    public User User { get; set; }
    public ICollection<CryptoTransaction> CryptoTransactions { get; set; } = new List<CryptoTransaction>();

    public CryptoWallet()
    {
        
    }

    public CryptoWallet(
        long id, 
        long userId, 
        string symbol, 
        decimal balance, 
        string walletAdress
        )
    {
        Id = id;
        UserId = userId;
        Symbol = symbol;
        Balance = balance;
        WalletAdress = walletAdress;
    }

}
