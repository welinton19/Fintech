using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.CryptoWallet;
using Fintech.Application.UseCases.CryptoWallet.Deposit;
using Fintech.Domain.IRepository;

namespace Fintech.Application.Service;

public class CryptoWalletService : ICryptoWalletService
{
    private readonly ICryptoWalletRepository _cryptoWalletRepository;

    public CryptoWalletService(ICryptoWalletRepository cryptoWalletRepository)
    {
        _cryptoWalletRepository = cryptoWalletRepository;
    }

    public Task<CryptoWalletResponse> CreateCryptoWalletAsync(CreateCryptoWalletRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteCryptoWalletAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<DepositResponse> DepositAsync(DepositRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<CryptoWalletResponse>> GetAllCryptoWalletsAsync()
    {
        throw new NotImplementedException();
    }

    public Task<CryptoWalletResponse> GetCryptoWalletByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<CryptoWalletResponse> UpdateCryptoWalletAsync(UpdateCryptoWalletRequest request)
    {
        throw new NotImplementedException();
    }
}
