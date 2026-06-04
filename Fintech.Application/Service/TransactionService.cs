using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.Payment.Processarpagamento;
using Fintech.Application.UseCases.Transactio;
using Fintech.Application.UseCases.Transactio.Update;
using Fintech.Domain.IRepository;

namespace Fintech.Application.Service;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    public TransactionService(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public Task<string> CreateTransactionAsync(long fromAccountId, long toAccountId, decimal amount)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteTransactionAsync(long transactionId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<TransactionResponse>> GetAllTransactionsAsync()
    {
        throw new NotImplementedException();
    }

    public Task<TransactionResponse> GetTransactionByIdAsync(long transactionId)
    {
        throw new NotImplementedException();
    }

    public Task<ProcessarPagamentoResponse> ProcessarPagamentoAsync(ProcessarPagamentoRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<TransactionResponse> UpdateTransactionAsync(UpdateTransactionRequest request)
    {
        throw new NotImplementedException();
    }
}
