namespace Fintech.Domain.Events;

public class CryptoConvertedEvent
{

    public long UserId { get; set; }
    public string FromCurrency { get; set; }  // "BTC"
    public string ToCurrency { get; set; }    // "BRL", "USD"
    public decimal Amount { get; set; }        // quanto BTC entrou
    public decimal ConvertedAmount { get; set; } // quanto fiat saiu
    public decimal QuotePrice { get; set; }    // ✅ cotação no momento
    public DateOnly ConvertedAt { get; set; }

}
