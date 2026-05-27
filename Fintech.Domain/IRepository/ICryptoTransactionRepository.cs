using Fintech.Domain.Entities;

namespace Fintech.Domain.IRepository;

public interface ICryptoTransactionRepository
{
    Task<CryptoTransaction> CreateAsync(CryptoTransaction cryptoTransaction);
    Task<CryptoTransaction> GetByIdAsync(long id);
    Task<IEnumerable<CryptoTransaction>> GetAllCryptoTransactionsAsync();
    Task<CryptoTransaction> UpdateAsync(CryptoTransaction cryptoTransaction);
    Task<CryptoTransaction> DeleteAsync(long id);
}
