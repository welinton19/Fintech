using Fintech.Domain.Entities;
using Fintech.Domain.IRepository;
using Fintech.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Fintech.Infrastructure.Repository;

public class CryptoTransactionRepository : ICryptoTransactionRepository
{
    private readonly FintechDbContext _context;

    public CryptoTransactionRepository(FintechDbContext context)
    {
        _context = context;
    }

    public async Task<CryptoTransaction> CreateAsync(CryptoTransaction cryptoTransaction)
    {
        if (cryptoTransaction == null) { throw new ArgumentNullException(nameof(cryptoTransaction)); }

        await _context.CryptoTransactions.AddAsync(cryptoTransaction);
        await _context.SaveChangesAsync();
        return cryptoTransaction;
    }

    public async Task<CryptoTransaction> DeleteAsync(long id)
    {
        var cryptoTransaction = await _context.CryptoTransactions.FindAsync(id);
        if (cryptoTransaction == null)
            return null;

        _context.CryptoTransactions.Remove(cryptoTransaction);
        await _context.SaveChangesAsync();
        return cryptoTransaction;
    }

    public async Task<IEnumerable<CryptoTransaction>> GetAllCryptoTransactionsAsync()
    {
        return await _context.CryptoTransactions.ToListAsync();
    }

    public async Task<CryptoTransaction> GetByIdAsync(long id)
    {
        return await _context.CryptoTransactions.FindAsync(id);
    }

    public async Task<CryptoTransaction> UpdateAsync(CryptoTransaction cryptoTransaction)
    {
        if (cryptoTransaction == null) { throw new ArgumentNullException(nameof(cryptoTransaction)); }

        _context.CryptoTransactions.Update(cryptoTransaction);
        await _context.SaveChangesAsync();
        return cryptoTransaction;
    }
}
