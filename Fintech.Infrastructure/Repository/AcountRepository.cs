using Fintech.Domain.Entities;
using Fintech.Domain.IRepository;
using Fintech.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Fintech.Infrastructure.Repository;

public class AcountRepository : IAcountRepository
{
    private readonly FintechDbContext _context;

    public AcountRepository(FintechDbContext context)
    {
        _context = context;
    }

    public async Task<Acount> CreateAsync(Acount acount)
    {
        if (acount == null) { throw new ArgumentNullException(nameof(acount)); }

        await _context.Accounts.AddAsync(acount);
        await _context.SaveChangesAsync();
        return acount;
    }

    public async Task<Acount> DeleteAsync(long id)
    {
        var acount = await _context.Accounts.FindAsync(id);
        if (acount == null)
            return null;

        _context.Accounts.Remove(acount);
        await _context.SaveChangesAsync();
        return acount;
    }

    public async Task<IEnumerable<Acount>> GetAllAcountsAsync()
    {
        return await _context.Accounts.ToListAsync();
    }

    public async Task<Acount> GetByIdAsync(long id)
    {
        return await _context.Accounts.FindAsync(id);
    }

    public async Task<Acount> UpdateAsync(Acount acount)
    {
        if (acount == null) { throw new ArgumentNullException(nameof(acount)); }

        _context.Accounts.Update(acount);
        await _context.SaveChangesAsync();
        return acount;
    }
}
