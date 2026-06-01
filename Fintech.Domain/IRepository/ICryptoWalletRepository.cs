using Fintech.Domain.Entities;

namespace Fintech.Domain.IRepository;

public interface ICryptoWalletRepository
{
    Task<CryptoWallet> CreateAsync(CryptoWallet cryptoWallet);
    Task<CryptoWallet> GetByIdAsync(long id);
    Task<IEnumerable<CryptoWallet>> GetAllCryptoWalletsAsync();
    Task<CryptoWallet> UpdateAsync(CryptoWallet cryptoWallet);
    Task<CryptoWallet> DeleteAsync(long id);
    Task<CryptoWallet> GetByUserIdAsync(long userId);
}
