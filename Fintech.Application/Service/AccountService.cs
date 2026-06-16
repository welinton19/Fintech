
using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.Account.CreayeAcount;
using Fintech.Application.UseCases.Account.GetAccount;
using Fintech.Application.UseCases.Account.UpdateAccount;
using Fintech.Domain.Entities;
using Fintech.Domain.IRepository;

namespace Fintech.Application.Service;

public class AccountService : IAccountService
{
    private readonly IAcountRepository _acountRepository;

    public AccountService(IAcountRepository acountRepository)
    {
        _acountRepository = acountRepository;
    }

    public async Task<CreateAccountResponse> CreateAccountAsync(CreateAccountRequest request)
    {
        var account = new Acount
        {
            UserId = request.UserId,
            Currency = request.Currency,
            Balance = request.Balance,
            IsActived = request.IsActived,
            CrateCount = DateOnly.FromDateTime(DateTime.UtcNow)
        };
        var createdAccount = await _acountRepository.CreateAsync(account);
        return new CreateAccountResponse { Id = createdAccount.Id };
    }

    public async Task<bool> DeleteAccountAsync(long id)
    {
        var account = await _acountRepository.DeleteAsync(id);
        if(account != null) {
            return true;
        }
        return false;
    }

    public async Task<GetAccountResponse> GetAccountByIdAsync(long accountId)
    {
        return await _acountRepository.GetByIdAsync(accountId) is Acount account
            ? new GetAccountResponse
            {
                Id = account.Id,
                UserId = account.UserId,
                Currency = account.Currency,
                Balance = account.Balance,
                IsActived = account.IsActived,
                CrateCount = account.CrateCount
            }
            : null;
    }

    public async Task<IEnumerable<GetAccountResponse>> GetAllAccountsAsync()
    {
        var accounts = await _acountRepository.GetAllAcountsAsync();
        var list = new List<GetAccountResponse>();
        foreach (var account in accounts) 
        {
            list.Add(new GetAccountResponse
            {
                Id = account.Id,
                UserId = account.UserId,
                Currency = account.Currency,
                Balance = account.Balance,
                IsActived = account.IsActived,
                CrateCount = account.CrateCount
            });
        }
        return list;
    }

    public async Task<decimal> GetBalanceAsync(long accountId)
    {
        var account = await _acountRepository.GetByIdAsync(accountId);
        return account?.Balance ?? 0;
    }

    public async Task<GetAccountResponse> UpdateAccountAsync(UpdateAccountRequest request)
    {
        var updadedAccount = new Acount
        {
            Id = request.Id,
            UserId = request.UserId,
            Currency = request.Currency,
            Balance = request.Balance,
            IsActived = request.IsActived
        };
        var updatedAccount = await _acountRepository.UpdateAsync(updadedAccount);
        return new GetAccountResponse
        {
            Id = updatedAccount.Id,
            UserId = updatedAccount.UserId,
            Currency = updatedAccount.Currency,
            Balance = updatedAccount.Balance,
            IsActived = updatedAccount.IsActived,
            CrateCount = updatedAccount.CrateCount
        };
    }
}
