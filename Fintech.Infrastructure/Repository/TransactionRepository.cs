using Fintech.Domain.Entities;
using Fintech.Domain.IRepository;
using Fintech.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;




namespace Fintech.Infrastructure.Repository;

public class TransactionRepository : ITransactionRepository
{
    private readonly FintechDbContext _context;

    public TransactionRepository(FintechDbContext context)
    {
        _context = context;
    }

    public async Task<Transaction> CreateAsync(Transaction transaction)
    {
        await _context.Transactions.AddAsync(transaction);
        await _context.SaveChangesAsync();
        return transaction;
    }

    public async Task<Transaction> DeleteAsync(long id)
    {
        var transaction = await _context.Transactions.FindAsync(id);
        if (transaction == null)
            return null;

        _context.Transactions.Remove(transaction);
        await _context.SaveChangesAsync();
        return transaction;
    }

    public async Task<IEnumerable<Transaction>> GetAllTransactionsAsync()
    {
        List<Transaction> transactions = await _context.Transactions
            .Include(t => t.Acount)
            .ToListAsync();
        return transactions;
    }

    public async Task<Transaction> GetByIdAsync(long id)
    {
        return await _context.Transactions
            .Include(t => t.Acount)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Transaction> UpdateAsync(Transaction transaction)
    {
        _context.Transactions.Update(transaction);
        await _context.SaveChangesAsync();
        return transaction;
    }

    
}