using Fintech.Application.UseCases.CryptoTransaction;

namespace Fintech.Application.InterfaceService;

public interface ICryptoTransactionService
{
    Task<CryptoTransactionResponse> CreateCryptoTransactionAsync(CreateCryptoTransactionRequest request);
    Task<CryptoTransactionResponse> GetCryptoTransactionByIdAsync(long id);
    Task<IEnumerable<CryptoTransactionResponse>> GetAllCryptoTransactionsAsync();
    Task<CryptoTransactionResponse> UpdateCryptoTransactionAsync(UpdateCryptoTransactionRequest request);
    Task<bool> DeleteCryptoTransactionAsync(long id);
}
