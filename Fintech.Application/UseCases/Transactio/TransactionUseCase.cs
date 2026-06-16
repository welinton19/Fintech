using Fintech.Domain.IRepository;

namespace Fintech.Application.UseCases.Transactio;

public class TransactionUseCase
{
    private readonly ITransactionRepository _transactionRepository;

    public TransactionUseCase(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task CreateTaskAsync(CreateTransactionRequest request, CreateTransactionResponse response)
    {
        var transaction = new Domain.Entities.Transaction
        {
            AcountId = request.fromAcountId,
            Amount = request.Amount,
            DateTransation = DateTime.UtcNow,
            DescriptionTransation = request.Description,

        };
        var createdTransaction = await _transactionRepository.CreateAsync(transaction);
        response.Id = createdTransaction.Id;
    }
}
