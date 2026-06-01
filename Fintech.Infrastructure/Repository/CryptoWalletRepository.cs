using Fintech.Domain.Entities;
using Fintech.Domain.IRepository;
using Fintech.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Fintech.Infrastructure.Repository;

public class CryptoWalletRepository : ICryptoWalletRepository
{
    private readonly FintechDbContext _context;

    public CryptoWalletRepository(FintechDbContext context)
    {
        _context = context;
    }

    public async Task<CryptoWallet> CreateAsync(CryptoWallet cryptoWallet)
    {
        if (cryptoWallet == null) { throw new ArgumentNullException(nameof(cryptoWallet)); }

        await _context.CryptoWallets.AddAsync(cryptoWallet);
        await _context.SaveChangesAsync();
        return cryptoWallet;
    }

    public async Task<CryptoWallet> DeleteAsync(long id)
    {
        var cryptoWallet = await _context.CryptoWallets.FindAsync(id);
        if (cryptoWallet == null)
            return null;

        _context.CryptoWallets.Remove(cryptoWallet);
        await _context.SaveChangesAsync();
        return cryptoWallet;
    }

    public async Task<IEnumerable<CryptoWallet>> GetAllCryptoWalletsAsync()
    {
        return await _context.CryptoWallets.ToListAsync();
    }

    public async Task<CryptoWallet> GetByIdAsync(long id)
    {
        return await _context.CryptoWallets.FindAsync(id);
    }

    public async Task<CryptoWallet> GetByUserIdAsync(long userId)
    {
        return await _context.CryptoWallets.FirstOrDefaultAsync(w => w.UserId == userId);
    }

    public async Task<CryptoWallet> UpdateAsync(CryptoWallet cryptoWallet)
    {
        if (cryptoWallet == null) { throw new ArgumentNullException(nameof(cryptoWallet)); }

        _context.CryptoWallets.Update(cryptoWallet);
        await _context.SaveChangesAsync();
        return cryptoWallet;
    }
}
