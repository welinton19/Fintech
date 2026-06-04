namespace Fintech.Application.Events;

public class PaymentProcessedEvent
{
    public long UserId { get; set; }
    public decimal FiatAmount { get; set; }
    public string FiatCurrency { get; set; }
    public decimal CryptoAmount { get; set; }
    public DateTime ExecutedAt { get; set; }
}
