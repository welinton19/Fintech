namespace Fintech.Application.UseCases.CryptoTransaction;

public class CryptoTransactionResponse
{
    public long Id { get; set; }
    public string CryptoCurrency { get; set; } = null!;
    public decimal Amount { get; set; }
    public decimal Price { get; set; }
    public DateTime TransactionDate { get; set; }
}
