using Fintech.Application.UseCases.CryptoWallet;
using Fintech.Application.UseCases.CryptoWallet.Deposit;

namespace Fintech.Application.InterfaceService;

public interface ICryptoWalletService
{
    Task<CryptoWalletResponse> CreateCryptoWalletAsync(CreateCryptoWalletRequest request);
    Task<CryptoWalletResponse> GetCryptoWalletByIdAsync(long id);
    Task<IEnumerable<CryptoWalletResponse>> GetAllCryptoWalletsAsync();
    Task<CryptoWalletResponse> UpdateCryptoWalletAsync(UpdateCryptoWalletRequest request);
    Task<bool> DeleteCryptoWalletAsync(long id);

    
    Task<DepositResponse> DepositAsync(DepositRequest request);
}
