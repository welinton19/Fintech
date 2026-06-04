using Fintech.Domain.Enum;

namespace Fintech.Application.UseCases.Payment.Processarpagamento;

public class ProcessarPagamentoRequest
{
    public long UserId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; }
    public string Description { get; set; }
    public PaymentType PaymentType { get; set; }
    public string? PixKeyDestino { get; set; }
    public string? BoletoCode { get; set; }
}
