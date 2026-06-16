

namespace Fintech.Application.UseCases.Transactio;

public class CreateTransactionRequest
{
    public long fromAcountId { get; set; }
    public long ToAccountId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
}
