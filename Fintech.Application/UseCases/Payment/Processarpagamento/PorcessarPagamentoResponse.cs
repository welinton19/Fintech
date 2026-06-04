namespace Fintech.Application.UseCases.Payment.Processarpagamento;

public class ProcessarPagamentoResponse
{
    public long TransactionId { get; set; }
    public long CryptoTransactionId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; }
    public decimal CryptoAmount { get; set; }
    public decimal QuotePrice { get; set; }
    public string Status { get; set; }
    public DateOnly ExecutedAt { get; set; }
}
