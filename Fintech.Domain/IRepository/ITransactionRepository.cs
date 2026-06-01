

using Fintech.Domain.Entities;

namespace Fintech.Domain.IRepository;

public interface ITransactionRepository
{
    Task<Transaction> CreateAsync(Transaction transaction);
    Task<Transaction> GetByIdAsync(long id);
    Task<IEnumerable<Transaction>> GetAllTransactionsAsync();
    Task<Transaction> UpdateAsync(Transaction transaction);
    Task<Transaction> DeleteAsync(long id);
}
