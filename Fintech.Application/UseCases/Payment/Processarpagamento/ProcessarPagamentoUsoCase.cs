using Fintech.Domain.Entities;
using Fintech.Domain.Enum;
using Fintech.Domain.Exception;
using Fintech.Domain.IRepository;
using Fintech.Infrastructure.Repository;


namespace Fintech.Application.UseCases.Payment.Processarpagamento;

public class ProcessarPagamentoUsoCase
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICryptoWalletRepository _cryptoWalletRepository;
    private readonly ICryptoTransactionRepository _cryptoTransactionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProcessarPagamentoUsoCase(
        ITransactionRepository transactionRepository,
        ICryptoWalletRepository cryptoWalletRepository,
        ICryptoTransactionRepository cryptoTransactionRepository,
        IUnitOfWork unitOfWork
        )
    {
        _transactionRepository = transactionRepository;
        _cryptoWalletRepository = cryptoWalletRepository;
        _cryptoTransactionRepository = cryptoTransactionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(long UserId, decimal Amount, string CryptoCurrency)
    {
        // 1 — Busca a carteira
        var wallet = await _cryptoWalletRepository.GetByUserIdAsync(UserId);
        if (wallet == null)
            throw new DomainException("Carteira não encontrada.");

        // 2 — Busca cotação (vai chamar serviço externo futuramente)
        var quotePrice = 350000m; // ex: 1 BTC = R$350.000
        var cryptoAmount = Amount / quotePrice;

        // 3 — Valida saldo
        if (wallet.Balance < cryptoAmount)
            throw new DomainException("Saldo de BTC insuficiente.");

        // 4 — Debita da carteira
        wallet.Balance -= cryptoAmount;
        await _cryptoWalletRepository.UpdateAsync(wallet);

        // 5 — Registra a transação cripto
        var cryptoTransaction = new Domain.Entities.CryptoTransaction
        {
            WalletId = wallet.Id,
            CryptoAmount = cryptoAmount,
            FiatAmount = Amount,
            QuotePrice = quotePrice,
            FiatCurrency = CryptoCurrency,
            Type = Domain.Enum._cryptoTransactionRepository.Sell,
            ExecutedAt = DateOnly.FromDateTime(DateTime.UtcNow)
        };
        await _cryptoTransactionRepository.CreateAsync(cryptoTransaction);

        // 6 — Registra a transação fiat
        var transaction = new Transaction
        {
            Amount = Amount,
            Currency = CryptoCurrency,
            Type = TypeTransaction.Debit,
            Status = TransactionStatus.Completed,
            DescriptionTransation = $"Pagamento via BTC convertido em {CryptoCurrency}",
            DateTransation = DateTime.UtcNow
        };
        await _transactionRepository.CreateAsync(transaction);

        // 7 — Confirma tudo atomicamente
        await _unitOfWork.CommitAsync();
    }
}

