using Fintech.Application.UseCases.Payment.Processarpagamento;
using Fintech.Application.UseCases.Transactio;
using Fintech.Application.UseCases.Transactio.Update;

namespace Fintech.Application.InterfaceService;

public interface ITransactionService
{
    Task<CreateTransactionResponse> CreateTransactionAsync(CreateTransactionRequest request);


    Task<ProcessarPagamentoResponse> ProcessarPagamentoAsync(ProcessarPagamentoRequest request);


    Task<TransactionResponse> GetTransactionByIdAsync(long transactionId);


    Task<IEnumerable<TransactionResponse>> GetAllTransactionsAsync();


    Task<TransactionResponse> UpdateTransactionAsync(UpdateTransactionRequest request);


    Task<bool> DeleteTransactionAsync(long transactionId);
}
