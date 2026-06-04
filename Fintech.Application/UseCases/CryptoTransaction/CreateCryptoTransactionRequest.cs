namespace Fintech.Application.UseCases.CryptoTransaction;

public class CreateCryptoTransactionRequest
{
    public string CryptoCurrency { get; set; } = null!;
    public decimal Amount { get; set; }
    public decimal Price { get; set; }
}
