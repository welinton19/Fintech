namespace Fintech.Application.UseCases.Transactio.Update;

public class UpdateTransactionRequest
{
    public long Id { get; set; }
    public string Description { get; set; }
    public string Status { get; set; }
}
