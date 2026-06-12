using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.CryptoTransaction;
using Fintech.Domain.Entities;
using Fintech.Domain.IRepository;
using MassTransit.Middleware;

namespace Fintech.Application.Service;

public class CryptoTransactionService : ICryptoTransactionService
{
    private readonly ICryptoTransactionRepository _cryptoTransactionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CryptoTransactionService(ICryptoTransactionRepository cryptoTransactionRepository, IUnitOfWork unitOfWork)
    {
        _cryptoTransactionRepository = cryptoTransactionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CryptoTransactionResponse> CreateCryptoTransactionAsync(CreateCryptoTransactionRequest request)
    {
        var transaction = new CryptoTransaction
        {
            WalletId = request.GetHashCode(),
            CryptoAmount = request.Amount,
            FiatAmount = request.Amount * request.Price,
            QuotePrice = request.Price,
            FiatCurrency = "BTC",
            Type = Domain.Enum._cryptoTransactionRepository.Buy,
            LinkedTransactionId = null,
            ExecutedAt = DateOnly.FromDateTime(DateTime.UtcNow)
        };
       
        return await _cryptoTransactionRepository.CreateAsync(transaction)
            .ContinueWith(t => new CryptoTransactionResponse
            {
                Id = t.Result.Id,
                CryptoCurrency = request.CryptoCurrency,
                Amount = request.Amount,
                Price = request.Price,
                TransactionDate = DateTime.UtcNow
            });

    }

    public async Task<bool> DeleteCryptoTransactionAsync(long id)
    {
        var transaction = await _cryptoTransactionRepository.GetByIdAsync(id);
        if (transaction == null)
             throw new InvalidOperationException("Transaction not found.");

         await _cryptoTransactionRepository.DeleteAsync(id);
         await _unitOfWork.CommitAsync();
        return true;

    }

    public async Task<IEnumerable<CryptoTransactionResponse>> GetAllCryptoTransactionsAsync()
    {
        var transactions = await _cryptoTransactionRepository.GetAllCryptoTransactionsAsync();
        var list = new List<CryptoTransactionResponse>();
        foreach (var transaction in transactions)
        {
            list.Add(new CryptoTransactionResponse
            {
                Id = transaction.Id,
                CryptoCurrency = transaction.FiatCurrency,
                Amount = transaction.CryptoAmount,
                Price = transaction.QuotePrice,
                TransactionDate = transaction.ExecutedAt.ToDateTime(TimeOnly.MinValue)
            });
        }
        return list;
    }

    public async Task<CryptoTransactionResponse> GetCryptoTransactionByIdAsync(long id)
    {
        var transaction = await _cryptoTransactionRepository.GetByIdAsync(id);
        if (transaction == null)
            throw new InvalidOperationException("Transaction not found.");

        return new CryptoTransactionResponse
        {
            Id = transaction.Id,
            CryptoCurrency = transaction.FiatCurrency,
            Amount = transaction.CryptoAmount,
            Price = transaction.QuotePrice,
            TransactionDate = transaction.ExecutedAt.ToDateTime(TimeOnly.MinValue)
        };
    }

    public async Task<CryptoTransactionResponse> UpdateCryptoTransactionAsync(UpdateCryptoTransactionRequest request)
    {
        var transaction = await _cryptoTransactionRepository.GetByIdAsync(request.Id);
        if (transaction == null)
            throw new InvalidOperationException("Transaction not found.");

        // Update the transaction properties based on the request
        transaction.CryptoAmount = request.Amount;
        transaction.QuotePrice = request.Price;

        await _cryptoTransactionRepository.UpdateAsync(transaction);
        await _unitOfWork.CommitAsync();

        return new CryptoTransactionResponse
        {
            Id = transaction.Id,
            CryptoCurrency = transaction.FiatCurrency,
            Amount = transaction.CryptoAmount,
            Price = transaction.QuotePrice,
            TransactionDate = transaction.ExecutedAt.ToDateTime(TimeOnly.MinValue)
        };
    }
}
