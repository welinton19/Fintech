using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.Account.CreayeAcount;
using Fintech.Application.UseCases.Account.GetAccount;
using Fintech.Application.UseCases.Account.UpdateAccount;
using Fintech.Domain.IRepository;

namespace Fintech.Application.Service;

public class AccountService : IAccountService
{
    private readonly IAcountRepository _acountRepository;

    public AccountService(IAcountRepository acountRepository)
    {
        _acountRepository = acountRepository;
    }

    public Task<CreateAccountResponse> CreateAccountAsync(CreateAccountRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAccountAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<GetAccountResponse> GetAccountByIdAsync(long accountId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<GetAccountResponse>> GetAllAccountsAsync()
    {
        throw new NotImplementedException();
    }

    public Task<decimal> GetBalanceAsync(long accountId)
    {
        throw new NotImplementedException();
    }

    public Task<GetAccountResponse> UpdateAccountAsync(UpdateAccountRequest request)
    {
        throw new NotImplementedException();
    }
}
