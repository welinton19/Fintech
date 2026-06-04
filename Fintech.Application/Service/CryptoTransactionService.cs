using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.CryptoTransaction;
using Fintech.Domain.IRepository;

namespace Fintech.Application.Service;

public class CryptoTransactionService : ICryptoTransactionService
{
    private readonly ITransactionRepository _transactionRepository;

    public CryptoTransactionService(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public Task<CryptoTransactionResponse> CreateCryptoTransactionAsync(CreateCryptoTransactionRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteCryptoTransactionAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<CryptoTransactionResponse>> GetAllCryptoTransactionsAsync()
    {
        throw new NotImplementedException();
    }

    public Task<CryptoTransactionResponse> GetCryptoTransactionByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<CryptoTransactionResponse> UpdateCryptoTransactionAsync(UpdateCryptoTransactionRequest request)
    {
        throw new NotImplementedException();
    }
}
