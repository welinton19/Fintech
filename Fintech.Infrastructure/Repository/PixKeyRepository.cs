using Fintech.Domain.Entities;
using Fintech.Domain.IRepository;
using Fintech.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Fintech.Infrastructure.Repository;

public class PixKeyRepository : IPixKeyRepository
{
    private readonly FintechDbContext _context;

    public PixKeyRepository(FintechDbContext context)
    {
        _context = context;
    }

    public async Task<PixKeyEntyti> CreateAsync(PixKeyEntyti pk)
    {
        if (pk == null) { throw new ArgumentNullException(nameof(pk)); }

        await _context.PixKeys.AddAsync(pk);
        await _context.SaveChangesAsync();
        return pk;
    }

    public async Task<PixKeyEntyti> DeleteAsync(long id)
    {
        var pk = await _context.PixKeys.FindAsync(id);
        if (pk == null)
            return null;

        _context.PixKeys.Remove(pk);
        await _context.SaveChangesAsync();
        return pk;
    }

    public async Task<IEnumerable<PixKeyEntyti>> GetAllPixKeysAsync()
    {
        return await _context.PixKeys.ToListAsync();
    }

    public async Task<PixKeyEntyti> GetByIdAsync(long id)
    {
        return await _context.PixKeys.FindAsync(id);
    }

    public async Task<IEnumerable<PixKeyEntyti>> GetByUserIdAsync(long userId)
    {
        return await _context.PixKeys
            .Where(pk => pk.UserId == userId)
            .ToListAsync();
    }

    public async Task<PixKeyEntyti> UpdateAsync(PixKeyEntyti pk)
    {
        if (pk == null) { throw new ArgumentNullException(nameof(pk)); }

        _context.PixKeys.Update(pk);
        await _context.SaveChangesAsync();
        return pk;
    }
}
