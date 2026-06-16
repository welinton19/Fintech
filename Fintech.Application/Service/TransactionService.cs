using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.Payment.Processarpagamento;
using Fintech.Application.UseCases.Transactio;
using Fintech.Application.UseCases.Transactio.Update;
using Fintech.Domain.Entities;
using Fintech.Domain.Enum;
using Fintech.Domain.IRepository;

namespace Fintech.Application.Service;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IAcountRepository _acountRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TransactionService(
        ITransactionRepository transactionRepository,
        IUnitOfWork unitOfWork,
        IAcountRepository acountRepository)
    {
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
        _acountRepository = acountRepository;
    }

    public async Task<CreateTransactionResponse> CreateTransactionAsync(CreateTransactionRequest request)
    {

        //var account = await _acountRepository.GetByIdAsync(fromAcountId);
        //if(account == null)
        //    throw new KeyNotFoundException($"Conta {fromAcountId} não encontrada.");

        

        var transaction = new Transaction
        {
            
            Id = request.fromAcountId,
            AcountId = request.ToAccountId,
            Amount = request.Amount,
            Currency = "BRL",
            Type = TypeTransaction.Debit,
            Status = TransactionStatus.Pending,
            DescriptionTransation = $"Transferência para conta {request.ToAccountId}",
            DateTransation = DateTime.UtcNow
        };

        await _transactionRepository.CreateAsync(transaction);
        await _unitOfWork.CommitAsync();

        return new CreateTransactionResponse
        {
            Id = transaction.Id
        };
    }

    public async Task<bool> DeleteTransactionAsync(long transactionId)
    {
        var transaction = await _transactionRepository.GetByIdAsync(transactionId);
        if (transaction == null)
            throw new KeyNotFoundException("Transação não encontrada.");

        await _transactionRepository.DeleteAsync(transactionId);
        await _unitOfWork.CommitAsync();
        return true;
    }

    public async Task<IEnumerable<TransactionResponse>> GetAllTransactionsAsync()
    {
        var transactions = await _transactionRepository.GetAllTransactionsAsync();
        var list = new List<TransactionResponse>();
        foreach (var transaction in transactions)
        {
            list.Add(new TransactionResponse
            {
                Id = transaction.Id,
                AccountId = transaction.AcountId,
                Amount = transaction.Amount,
                Currency = transaction.Currency,
                Type = transaction.Type.ToString(),
                Status = transaction.Status.ToString(),
                Description = transaction.DescriptionTransation,
                CreatedAt = transaction.DateTransation
            });
        }
        return list;
    }

    public async Task<TransactionResponse> GetTransactionByIdAsync(long transactionId)
    {
        var transaction = await _transactionRepository.GetByIdAsync(transactionId);
        if (transaction == null)
            throw new KeyNotFoundException("Transação não encontrada.");

        return new TransactionResponse
        {
            Id = transaction.Id,
            AccountId = transaction.AcountId,
            Amount = transaction.Amount,
            Currency = transaction.Currency,
            Type = transaction.Type.ToString(),
            Status = transaction.Status.ToString(),
            Description = transaction.DescriptionTransation,
            CreatedAt = transaction.DateTransation
        };
    }

    public async Task<ProcessarPagamentoResponse> ProcessarPagamentoAsync(
        ProcessarPagamentoRequest request)
    {
        
        var quotePrice = 350000m; 

        var cryptoAmount = request.Amount / quotePrice;

        var transaction = new Transaction
        {
            AcountId = request.UserId,
            Amount = request.Amount,
            Currency = request.Currency,
            Type = TypeTransaction.Debit,
            Status = TransactionStatus.Completed,
            DescriptionTransation = request.Description,
            DateTransation = DateTime.UtcNow
        };

        await _transactionRepository.CreateAsync(transaction);
        await _unitOfWork.CommitAsync();

        return new ProcessarPagamentoResponse
        {
            TransactionId = transaction.Id,
            Amount = request.Amount,
            Currency = request.Currency,
            CryptoAmount = cryptoAmount,
            QuotePrice = quotePrice,
            Status = "Completed",
            ExecutedAt = DateOnly.FromDateTime(transaction.DateTransation),
        };
    }

    public async Task<TransactionResponse> UpdateTransactionAsync(
        UpdateTransactionRequest request)
    {
        var transaction = await _transactionRepository.GetByIdAsync(request.Id);
        if (transaction == null)
            throw new KeyNotFoundException("Transação não encontrada.");

        transaction.DescriptionTransation = request.Description;
        transaction.Status = Enum.Parse<TransactionStatus>(request.Status);

        await _transactionRepository.UpdateAsync(transaction);
        await _unitOfWork.CommitAsync();

        return new TransactionResponse
        {
            Id = transaction.Id,
            AccountId = transaction.AcountId,
            Amount = transaction.Amount,
            Currency = transaction.Currency,
            Type = transaction.Type.ToString(),
            Status = transaction.Status.ToString(),
            Description = transaction.DescriptionTransation,
            CreatedAt = transaction.DateTransation
        };
    }
}