using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.CryptoTransaction;
using Fintech.Domain.Entities;
using Fintech.Domain.IRepository;
using MassTransit.Middleware;

namespace Fintech.Application.Service;

public class CryptoTransactionService : ICryptoTransactionService
{
    private readonly ICryptoTransactionRepository _cryptoTransactionRepository;
    private readonly ICryptoWalletRepository _cryptoWalletRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CryptoTransactionService(ICryptoTransactionRepository cryptoTransactionRepository, IUnitOfWork unitOfWork, ICryptoWalletRepository cryptoWalletRepository)
    {
        _cryptoTransactionRepository = cryptoTransactionRepository;
        _unitOfWork = unitOfWork;
        _cryptoWalletRepository = cryptoWalletRepository;
    }

    public async Task<CryptoTransactionResponse> CreateCryptoTransactionAsync(CreateCryptoTransactionRequest request)
    {
        var transaction = new CryptoTransaction
        {
            WalletId = request.WalletId,
            CryptoAmount = request.Amount,
            FiatAmount = request.Amount * request.Price,
            QuotePrice = request.Price,
            FiatCurrency = "BTC",
            Type = Domain.Enum._cryptoTransactionRepository.Buy,
            LinkedTransactionId = null,
            ExecutedAt = DateOnly.FromDateTime(DateTime.UtcNow)
        };
       
        var created = await _cryptoTransactionRepository.CreateAsync(transaction);
        await _unitOfWork.CommitAsync();
        return new CryptoTransactionResponse 
        {
            Id = created.Id,
            WalletId = created.WalletId,
            FiatAmount = created.FiatAmount,
            FiatCurrency = created.FiatCurrency,
            LinkedTransactionId = created.LinkedTransactionId,
            QuotePrice = created.QuotePrice,
            Type = created.Type,
            CryptoAmount = created.CryptoAmount,
            ExecutedAt = created.ExecutedAt,
            
        };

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
                
                WalletId = transaction.WalletId,
                FiatAmount = transaction.FiatAmount,
                FiatCurrency = transaction.FiatCurrency,
                LinkedTransactionId = transaction.LinkedTransactionId,
                QuotePrice = transaction.QuotePrice,
                Type = transaction.Type,
                CryptoAmount = transaction.CryptoAmount,
                ExecutedAt = transaction.ExecutedAt,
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
            WalletId = transaction.WalletId,
            FiatAmount = transaction.FiatAmount,
            FiatCurrency = transaction.FiatCurrency,
            LinkedTransactionId = transaction.LinkedTransactionId,
            QuotePrice = transaction.QuotePrice,
            Type = transaction.Type,
            CryptoAmount = transaction.CryptoAmount,
            ExecutedAt = transaction.ExecutedAt,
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
            WalletId = transaction.WalletId,
            FiatAmount = transaction.FiatAmount,
            FiatCurrency = transaction.FiatCurrency,
            LinkedTransactionId = transaction.LinkedTransactionId,
            QuotePrice = transaction.QuotePrice,
            Type = transaction.Type,
            CryptoAmount = transaction.CryptoAmount,
            ExecutedAt = transaction.ExecutedAt,
        };
    }
}
