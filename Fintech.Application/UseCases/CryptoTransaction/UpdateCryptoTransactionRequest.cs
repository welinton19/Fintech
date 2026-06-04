namespace Fintech.Application.UseCases.CryptoTransaction;

public class UpdateCryptoTransactionRequest
{
    public long Id { get; set; }
    public string CryptoCurrency { get; set; } = null!;
    public decimal Amount { get; set; }
    public decimal Price { get; set; }
}
