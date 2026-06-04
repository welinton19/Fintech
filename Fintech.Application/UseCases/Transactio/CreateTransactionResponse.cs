namespace Fintech.Application.UseCases.Transactio;

public class CreateTransactionResponse
{
    public long Id { get; set; }
    public string Message { get; set; }
    public string Status { get; set; }
    public string TransactionId { get; set; }
}
