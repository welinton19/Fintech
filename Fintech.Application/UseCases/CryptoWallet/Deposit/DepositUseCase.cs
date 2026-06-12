using Fintech.Domain.IRepository;

namespace Fintech.Application.UseCases.CryptoWallet.Deposit;

public class DepositUseCase
{
    private readonly ICryptoWalletRepository _cryptoWalletRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DepositUseCase(
        ICryptoWalletRepository cryptoWalletRepository,
        IUnitOfWork unitOfWork)
    {
        _cryptoWalletRepository = cryptoWalletRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<DepositResponse> ExecuteAsync(DepositRequest request)
    {
        
        var wallet = await _cryptoWalletRepository.GetByIdAsync(request.WalletId);
        if (wallet == null)
            throw new KeyNotFoundException("Carteira não encontrada.");

        
        if (request.Amount <= 0)
            throw new ArgumentException("Valor do depósito deve ser maior que zero.");

        
        wallet.Balance += request.Amount;

        
        await _cryptoWalletRepository.UpdateAsync(wallet);
        await _unitOfWork.CommitAsync();

      
        return new DepositResponse
        {
            WalletId = wallet.Id,
            NovoSaldo = wallet.Balance,
            ValorDepositado = request.Amount,
            Symbol = wallet.Symbol,
            DepositadoEm = DateTime.UtcNow
        };
    }
}