using Fintech.Application.UseCases.Account.CreayeAcount;
using Fintech.Application.UseCases.Account.GetAccount;
using Fintech.Application.UseCases.Account.UpdateAccount;


namespace Fintech.Application.InterfaceService;

public interface IAccountService
{
    Task<CreateAccountResponse> CreateAccountAsync(CreateAccountRequest request);
    Task<GetAccountResponse> GetAccountByIdAsync(long accountId);
    Task<decimal> GetBalanceAsync(long accountId);              
    Task<IEnumerable<GetAccountResponse>> GetAllAccountsAsync();
    Task<GetAccountResponse> UpdateAccountAsync(UpdateAccountRequest request);
    Task<bool> DeleteAccountAsync(long id);

}
