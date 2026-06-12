using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.CryptoWallet;
using Fintech.Application.UseCases.CryptoWallet.Deposit;
using Fintech.Domain.Entities;
using Fintech.Domain.IRepository;



namespace Fintech.Application.Service;

public class CryptoWalletService : ICryptoWalletService
{
    private readonly ICryptoWalletRepository _cryptoWalletRepository;
    private readonly IUnitOfWork _uniOf;

    public CryptoWalletService(ICryptoWalletRepository cryptoWalletRepository, IUnitOfWork uniOf)
    {
        _cryptoWalletRepository = cryptoWalletRepository;
        _uniOf = uniOf;
    }

    public async Task<CryptoWalletResponse> CreateCryptoWalletAsync(CreateCryptoWalletRequest request)
    {
        var wallet = new CryptoWallet
        {
            UserId = request.UserId,
            Balance = request.InitialBalance,
            Symbol = request.Currency,
            WalletAdress = request.WalletAddress,
            CreatedAt = request.CreatedAt,

        };
        await _cryptoWalletRepository.CreateAsync(wallet);
        await _uniOf.CommitAsync();
        return new CryptoWalletResponse 
        {
            Id = wallet.Id,
            UserId = wallet.UserId,
            WalletAdress = wallet.WalletAdress, 
            CreatedAt = wallet.CreatedAt,
            Balance = wallet.Balance,
            Symbol = wallet.Symbol,
        };
         


    }

    public async Task<bool> DeleteCryptoWalletAsync(long id)
    {
        var delet = await _cryptoWalletRepository.DeleteAsync(id);
        if (delet == null)
            throw new KeyNotFoundException("Cryptowallet not found! im sorry.");

        await _cryptoWalletRepository.DeleteAsync(id);
        await _uniOf.CommitAsync();
        return true;
    }

    public async Task<DepositResponse> DepositAsync(DepositRequest request)
    {
        var deposito = await _cryptoWalletRepository.GetByIdAsync(request.WalletId);
        if (deposito == null)
            throw new KeyNotFoundException("CryptoWallet not found, Sorry");

        deposito.Balance += request.Amount;

        await _cryptoWalletRepository.UpdateAsync(deposito);
        await _uniOf.CommitAsync();
        return new DepositResponse
        {
            WalletId = request.WalletId,
            NovoSaldo = request.Balance,
            ValorDepositado = request.Amount,
            Symbol = request.Symbol,
            DepositadoEm = DateTime.UtcNow

        };
    }

    public async Task<IEnumerable<CryptoWalletResponse>> GetAllCryptoWalletsAsync()
    {
        var todos = await _cryptoWalletRepository.GetAllCryptoWalletsAsync();
        var list = new List<CryptoWalletResponse>();
        foreach(var to in todos) 
        {
            list.Add(new CryptoWalletResponse
            {
                Id = to.Id,
                UserId = to.UserId,
                Balance = to.Balance,
                WalletAdress = to.WalletAdress,
                Symbol = to.Symbol,
            });
        }
        return list;
    }

    public async Task<CryptoWalletResponse> GetCryptoWalletByIdAsync(long id)
    {
        var deposit = await _cryptoWalletRepository.GetByUserIdAsync(id);
        if (deposit == null) 
            throw new KeyNotFoundException("User Invalid, sorry");

        return new CryptoWalletResponse
        {
            Id = deposit.Id,
            UserId = deposit.UserId,
            Balance = deposit.Balance,
            WalletAdress = deposit.WalletAdress,
            CreatedAt = deposit.CreatedAt,
            Symbol = deposit.Symbol,
        };
    }

    public async Task<CryptoWalletResponse> UpdateCryptoWalletAsync(UpdateCryptoWalletRequest request)
    {
        var deposit = await _cryptoWalletRepository.GetByIdAsync(request.Id);
        if (deposit == null)
            throw new KeyNotFoundException("User Not Found, Sorry");

        await _cryptoWalletRepository.UpdateAsync(deposit);
        await _uniOf.CommitAsync();

        return new CryptoWalletResponse
        {
            Id = request.Id,
            UserId = request.UserId,
            Balance = request.Balance,
            WalletAdress= request.WalletAdress,
            
        };
    }
}
