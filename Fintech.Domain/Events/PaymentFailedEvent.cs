namespace Fintech.Domain.Events;

public class PaymentFailedEvent
{
    public long UserId { get; set; }
    public decimal FiatAmount { get; set; }
    public string FiatCurrency { get; set; }
    public decimal CryptoAmount { get; set; }
    public DateTime FailedAt { get; set; }
    public string FailureReason { get; set; }
}
