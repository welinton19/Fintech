using Fintech.Domain.IRepository;
using Fintech.Infrastructure.Data;

namespace Fintech.Infrastructure.Repository;

public class UnitOfWork : IUnitOfWork
{
    private readonly FintechDbContext _context;

    public UnitOfWork(FintechDbContext context)
    {
        _context = context;
    }

    public async Task CommitAsync()
    {
        using var dbtransaction = await _context.Database.BeginTransactionAsync();
        try
        {
            await _context.SaveChangesAsync();
            await dbtransaction.CommitAsync();
        }
        catch
        {
            await dbtransaction.RollbackAsync();
            throw;
        }
    }
}
